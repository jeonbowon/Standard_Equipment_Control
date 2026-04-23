using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XCommonLib.Common
{
    /// <summary>
    /// 일자별 롤링 파일 로그 (Text / CSV) - .NET Framework 4.8 / C# 7.3
    /// - 스레드 안전(lock)
    /// - N일 이전 로그 삭제
    /// - 선택적 미러 복사(예: 모니터링 폴더)
    /// </summary>
    public class XLog : IDisposable
    {
        public enum LogFormat
        {
            Text,
            Csv
        }

        private readonly object _lock = new object();

        /// <summary>
        /// Log를 남기기 위한 File Handle
        /// </summary>
        private FileStream _fs;

        /// <summary>
        /// File에 쓰기위한 StreamWriter
        /// </summary>
        private StreamWriter _writer;

        private string _dir;
        private string _prefix;         // Text 모드에서만 사용 (파일명 prefix)
        private LogFormat _format;
        private string _ext;            // ".log" or ".csv"
        private string _currentDate;    // "yyyyMMdd"
        private string _fullPath;       // 현재 열려있는 로그 파일 경로
        private bool _opened;

        private ushort _keepDays = 30;
        private bool _deleteAllOlderThanKeepDays = true; // true: N일 이전 전부 삭제, false: 정확히 N일 전 1개만 삭제

        // CSV 전용
        private bool _writeCsvHeaderOnce;
        private string _csvHeader;

        // 미러 : 모니터링 폴더
        private bool _useMirrorCopy;
        private string _mirrorDir;

        // 인코딩
        private readonly Encoding _encoding;

        public XLog()
            : this(new UTF8Encoding(true)) // BOM 포함(엑셀 호환)
        {
        }
        public XLog(Encoding encoding)
        {
            _encoding = encoding ?? new UTF8Encoding(true);
        }

        /// <summary>로그 보존 일수 설정(기본 30일)</summary>
        public void SetKeepDays(ushort days)
        {
            if (days < 1) days = 1;
            _keepDays = days;
        }

        /// <summary>
        /// N일 이전 파일 삭제 방식을 선택합니다.
        /// true: 기준일 이전의 모든 파일 삭제(권장), false: 정확히 N일 전 1일치만 삭제(구코드 호환)
        /// </summary>
        public void SetDeleteAllOlderThanKeepDays(bool value)
        {
            _deleteAllOlderThanKeepDays = value;
        }

        /// <summary>미러 복사(옵션): 로그가 갱신될 때 지정 폴더로 덮어쓰기 복사.</summary>
        public void EnableMirrorCopy(string mirrorDirectory)
        {
            if (string.IsNullOrWhiteSpace(mirrorDirectory)) return;
            _useMirrorCopy = true;
            _mirrorDir = mirrorDirectory;
        }

        /// <summary>
        /// Text 로그 오픈(파일명: {prefix}_yyyyMMdd.log)
        /// </summary>
        public void OpenText(string directory, string prefix)
        {
            if (string.IsNullOrWhiteSpace(directory)) throw new ArgumentNullException("directory");
            if (string.IsNullOrWhiteSpace(prefix)) throw new ArgumentNullException("prefix");

            prefix = prefix.TrimEnd(':');

            lock (_lock)
            {
                _dir = directory;
                _prefix = prefix;
                _format = LogFormat.Text;
                _ext = ".log";
                _csvHeader = null;
                _writeCsvHeaderOnce = false;

                EnsureDirectory(_dir);
                if (_useMirrorCopy) EnsureDirectory(_mirrorDir);

                OpenOrRollIfNeeded(DateTime.Now);
            }
        }
        /// <summary>
        /// CSV 로그 오픈(파일명: yyyyMMdd.csv)
        /// </summary>
        public void OpenCsv(string directory, string csvHeaderIfNewFile)
        {
            if (string.IsNullOrWhiteSpace(directory)) throw new ArgumentNullException("directory");

            lock (_lock)
            {
                _dir = directory;
                _prefix = null; // CSV는 prefix 없이 날짜만 사용
                _format = LogFormat.Csv;
                _ext = ".csv";
                _csvHeader = csvHeaderIfNewFile;
                _writeCsvHeaderOnce = !string.IsNullOrEmpty(_csvHeader);

                EnsureDirectory(_dir);
                if (_useMirrorCopy) EnsureDirectory(_mirrorDir);

                OpenOrRollIfNeeded(DateTime.Now);
            }
        }
        /// <summary>
        /// 텍스트 한 줄을 씁니다. (Text 모드에서 사용)
        /// </summary>
        public void TextOut(string message)
        {
            if (message == null) return;

            lock (_lock)
            {
                if (!_opened) return;
                var now = DateTime.Now;
                if (!IsSameDate(now))
                {
                    // 날짜가 바뀌면 롤링
                    OpenOrRollIfNeeded(now);
                }

                var ts = now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                _writer.WriteLine(ts + "    " + message);
                _writer.Flush();

                TryMirrorCopy();
            }
        }
        /// <summary>
        /// CSV 한 줄을 씁니다. (Csv 모드에서 사용)
        /// - 쉼표가 들어갈 수 있는 값은 따옴표로 감싸지 않습니다(필요시 상위에서 정제).
        /// </summary>
        public void CsvOut(string csvLine)
        {
            if (csvLine == null) return;

            lock (_lock)
            {
                if (!_opened) return;
                var now = DateTime.Now;
                if (!IsSameDate(now))
                {
                    OpenOrRollIfNeeded(now);
                }

                var ts = now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                _writer.WriteLine(ts + "," + csvLine);
                _writer.Flush();

                TryMirrorCopy();
            }
        }
        /// <summary>
        /// Text/Csv 구분 없이 단일 API로 쓰고 싶을 때 사용.
        /// Text: message 그대로 기록 / Csv: message를 CSV line의 나머지 칼럼으로 씀
        /// </summary>
        public void Write(string message)
        {
            if (_format == LogFormat.Csv)
                CsvOut(message);
            else
                TextOut(message);
        }

        /// <summary>명시적 닫기(리소스 해제)</summary>
        public void CloseFile()
        {
            lock (_lock)
            {
                SafeDisposeWriter();
                SafeDisposeStream();
                _opened = false;
                _fullPath = null;
                _currentDate = null;
            }
        }

        public void Dispose()
        {
            CloseFile();
        }

        // -------------------- 내부 유틸 --------------------

        private void OpenOrRollIfNeeded(DateTime now)
        {
            var dateToken = now.ToString("yyyyMMdd");

            // 같은 파일이면 재사용
            if (_opened && string.Equals(_currentDate, dateToken, StringComparison.Ordinal))
                return;

            // 기존 파일 닫기
            SafeDisposeWriter();
            SafeDisposeStream();

            // 파일 경로 계산
            string fileName;
            if (_format == LogFormat.Text)
                fileName = string.Format("{0}_{1}{2}", _prefix, dateToken, _ext);
            else
                fileName = string.Format("{0}{1}", dateToken, _ext);

            _fullPath = Path.Combine(_dir, fileName);

            // 파일 열기
            _fs = new FileStream(_fullPath, FileMode.Append, FileAccess.Write, FileShare.Read);
            _writer = new StreamWriter(_fs, _encoding);
            _writer.AutoFlush = true;

            // CSV 헤더(신규 파일인 경우만 1회)
            if (_format == LogFormat.Csv && _writeCsvHeaderOnce && new FileInfo(_fullPath).Length == 0)
            {
                _writer.WriteLine("Date Time," + _csvHeader);
                _writer.Flush();
            }

            _currentDate = dateToken;
            _opened = true;

            // 보존 정책 적용
            TryDeleteOldFiles(now);
        }

        private void TryDeleteOldFiles(DateTime now)
        {
            try
            {
                if (_deleteAllOlderThanKeepDays)
                {
                    // N일 이전 파일 모두 삭제
                    var cutoff = now.Date.AddDays(-_keepDays);
                    var pattern = _format == LogFormat.Text ? (_prefix + "_*" + _ext) : ("*" + _ext);
                    var files = Directory.GetFiles(_dir, pattern);

                    for (int i = 0; i < files.Length; i++)
                    {
                        var fi = new FileInfo(files[i]);
                        // 파일명에서 날짜 토큰을 파싱(성능상 간단히 LastWriteTime으로도 충분)
                        if (fi.LastWriteTime.Date < cutoff)
                        {
                            TryDelete(fi.FullName);
                        }
                    }
                }
                else
                {
                    // 구코드 호환: 정확히 N일 전 1개만 삭제
                    var target = now.Date.AddDays(-_keepDays);
                    string name = (_format == LogFormat.Text)
                        ? string.Format("{0}_{1}{2}", _prefix, target.ToString("yyyyMMdd"), _ext)
                        : string.Format("{0}{1}", target.ToString("yyyyMMdd"), _ext);

                    var path = Path.Combine(_dir, name);
                    TryDelete(path);
                }
            }
            catch { /* 보존정책은 실패해도 로깅은 계속 */ }
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch { /* 삭제 실패 무시 */ }
        }

        private bool IsSameDate(DateTime now)
        {
            return string.Equals(_currentDate, now.ToString("yyyyMMdd"), StringComparison.Ordinal);
        }

        private static void EnsureDirectory(string dir)
        {
            if (string.IsNullOrEmpty(dir)) return;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        }

        private void TryMirrorCopy()
        {
            if (!_useMirrorCopy || string.IsNullOrEmpty(_mirrorDir) || string.IsNullOrEmpty(_fullPath)) return;

            try
            {
                var mirrorPath = Path.Combine(_mirrorDir, Path.GetFileName(_fullPath));
                File.Copy(_fullPath, mirrorPath, true);
            }
            catch
            {
                // 미러 실패는 치명적이지 않으므로 무시(원 로그는 정상 유지)
            }
        }

        private void SafeDisposeWriter()
        {
            try { if (_writer != null) _writer.Close(); }
            catch { }
            finally { _writer = null; }
        }

        private void SafeDisposeStream()
        {
            try { if (_fs != null) _fs.Close(); }
            catch { }
            finally { _fs = null; }
        }
    }
}
