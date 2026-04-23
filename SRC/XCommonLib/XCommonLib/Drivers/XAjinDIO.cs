using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using XCommonLib.Common;

namespace XCommonLib.Drivers
{
    public class XAjinDIO : IDisposable
    {
        private bool _disposed;
        private List<XAjinDIOItem> _items = new List<XAjinDIOItem>();
        public List<XAjinDIOItem> Items => _items;
        public int InputCount { get; private set; }
        public int OutputCount { get; private set; }        
        public bool IsInitialized { get; private set; }
        
        private readonly XLog _log;
        private void Log(string msg)
        {
            try { _log?.TextOut("[XAjinDIO] " + msg); } catch { /* ignore */ }
        }

        public bool this[int index]
        {
            get
            {
                try
                {
                    var v = _items[index].ReadBit();
                    Log($"Read Items[{index}] -> {v}");
                    return v;
                }
                catch (Exception ex)
                {
                    Log($"Read Items[{index}] EX: {ex.Message}");
                    throw;
                }
            }
            set
            {
                try
                {
                    _items[index].WriteBit(value);
                    Log($"Write Items[{index}] <- {value}");
                }
                catch (Exception ex)
                {
                    Log($"Write Items[{index}] EX: {ex.Message}");
                    throw;
                }
            }
        }

        public XAjinDIO()
        {
            var logDir = @"D:\Applications#\SEM_Trimmer\Log\Driver";            
            if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);

            _log = new XLog();
            _log.SetKeepDays(30);
            _log.OpenText(logDir, "AjinDIO"); // AjinDIO_yyyyMMdd.log
            Log("****************** XLog opened *******************");

            Log("ctor: OpenDevice() 호출");
            if (!OpenDevice())
            {
                Log("ctor: OpenDevice 실패 -> 예외");
                throw new InvalidOperationException("Ajin DIO 초기화 실패");
            }

            Log("ctor: Load() 호출");
            if (!Load())
            {
                Log("ctor: Load 실패(DIO.txt 없음/파싱 오류). 정책상 계속 진행");
            }
        }

        /// <summary>
        /// Ajin AXL 라이브러리를 Open하고, DIO 모듈 존재 여부를 확인한다.
        /// </summary>
        public bool OpenDevice()
        {
            IsInitialized = false;

            if (XCommon.Simulation_Ajin)
            {
                Log("OpenDevice: [SIM] 모드 - Ajin SDK 호출 우회");
                IsInitialized = true;
                return true;
            }

            try
            {
                Log("OpenDevice: 시작");

                // 1) AXL 라이브러리 오픈
                if (CAXL.AxlIsOpened() == 0) // 0: not opened
                {
                    Log("OpenDevice: AxlOpen(0) 호출");
                    uint rc = CAXL.AxlOpen(0);
                    Log($"OpenDevice: AxlOpen rc=0x{rc:X8}");
                    if (rc != 0) // AXT_RT_SUCCESS == 0
                        return false;
                }
                else
                {
                    Log("OpenDevice: AxlIsOpened() == 1 (이미 오픈됨)");
                }

                // 2) DIO 모듈 존재 여부 확인
                uint dioExist = 0;
                uint rt = CAXD.AxdInfoIsDIOModule(ref dioExist);
                Log($"OpenDevice: AxdInfoIsDIOModule rt=0x{rt:X8}, exist={dioExist}");
                if (rt != 0 || dioExist == 0)
                {
                    Log("OpenDevice: DIO 모듈 없음 또는 호출 실패");
                    return false;
                }

                // 3) 모듈 개수 참고
                int moduleCount = 0;
                rt = CAXD.AxdInfoGetModuleCount(ref moduleCount);
                Log($"OpenDevice: AxdInfoGetModuleCount rt=0x{rt:X8}, count={moduleCount}");
                if (rt != 0)
                {
                    Log("OpenDevice: AxdInfoGetModuleCount 실패");
                    return false;
                }

                IsInitialized = true;
                Log("OpenDevice: 성공");
                return true;
            }
            catch (DllNotFoundException e)
            {
                Log("OpenDevice: DllNotFoundException " + e.Message);
                return false;
            }
            catch (Exception ex)
            {
                Log("OpenDevice: EX " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// DIO 매핑 파일 로드
        /// </summary>
        public bool Load(string filename = "DIO.txt")
        {
            _items.Clear();
            InputCount = 0;
            OutputCount = 0;

            try
            {
                string dioFolder = Path.Combine(Application.StartupPath, "System", "IO");
                if (!Directory.Exists(dioFolder))
                {
                    Directory.CreateDirectory(dioFolder);
                    Log("Load: IO 폴더 생성 -> " + dioFolder);
                }

                string path = Path.Combine(dioFolder, filename);
                if (!File.Exists(path))
                {
                    Log("Load: 파일 없음 -> " + path);
                    return false;
                }

                Log("Load: 시작 -> " + path);
                int lineNo = 0;
                int index = 0;
                // 파일을 UTF-8 인코딩으로 한 줄씩 읽으며 파싱
                foreach (var line in File.ReadLines(path, Encoding.UTF8))
                {
                    lineNo++;
                    // 공백 정리(앞뒤) 및 Null 안전 처리
                    var raw = line == null ? null : line.Trim();
                    // 빈 줄 또는 전체 주석(#로 시작) 라인은 건너뜀
                    if (string.IsNullOrEmpty(raw) || raw.StartsWith("#")) continue; // 빈줄/주석

                    // 콤마(,) 기준으로 필드 분리, 최소 7개 필드 필요
                    string[] result = raw.Split(',');
                    if (result.Length < 7)
                    {
                        // 형식이 모자라면 해당 라인만 스킵하고 계속 진행
                        Log($"Load: 형식 오류(line {lineNo}) '{raw}'");
                        continue;
                    }

                    try
                    {
                        // 각 필드 파싱
                        //  - 숫자 파싱에서 Format 예외가 발생할 수 있으므로 try/catch 바깥에서 감쌈
                        //  - 필요시 TryParse로 바꾸고, 실패 시 continue 처리도 가능
                        var dio = new XAjinDIOItem(index)
                        {
                            Index = int.Parse(result[0]),
                            ModuleIndex = short.Parse(result[1]),
                            ModuleSubIndex = ushort.Parse(result[2]),
                            LabelName = result[3].Trim(),
                            Name = result[4].Trim(),
                            InOutType = (int.Parse(result[5]) == 0) ? InOutType.Input : InOutType.Output,
                            ContactType = (int.Parse(result[6]) == 0) ? ContactType.NormalOpen : ContactType.NormalClose
                        };

                        // 카운터 갱신
                        if (dio.InOutType == InOutType.Input) InputCount++;
                        else OutputCount++;

                        // 아이템 컬렉션에 추가하고 내부 index 증가
                        _items.Add(dio);
                        index++;
                    }
                    catch (Exception exLine)
                    {
                        Log($"Load: 파싱 실패(line {lineNo}) {exLine.Message} / '{raw}'");
                    }
                }

                Log($"Load: 완료 Items={_items.Count}, IN={InputCount}, OUT={OutputCount}");

                // 하나라도 읽혔다면 true(정상), 모두 실패해도 true를 줄 것인지 정책에 따라 다를 수 있음
                //  - 현재 정책: 파일을 읽고 루프를 수행했으면 true (파일 없으면 위에서 false)
                return true;
            }
            catch (Exception ex)
            {
                Log("Load: EX " + ex.Message);
                return false;
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                Log("Dispose: 호출");
                //CAXL.AxlClose();
                _disposed = true;
            }
        }
    }
}
