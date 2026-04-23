using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Collections;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using System.Text.RegularExpressions;

namespace XCommonLib.Drivers
{
    /// <summary>
    /// SQLite 기반 장비용 DB 드라이버 (x64 전용, Parameter 방식 전용)
    /// </summary>
    public class XSqlite
    {
        private SqliteConnection _conn;
        public SqliteConnection DBConnection => _conn;

        static XSqlite()
        {
            // 네이티브 번들 초기화 (안전장치)
            SQLitePCL.Batteries_V2.Init();
        }

        public void Open(string dbFilePath)
        {
            try
            {
                if (_conn != null && _conn.State == ConnectionState.Open) return;

                var cs = $"Data Source={dbFilePath};";
                _conn = new SqliteConnection(cs);
                _conn.Open();

                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "PRAGMA journal_mode=WAL;"; // 읽기 동시성
                    cmd.ExecuteNonQuery();
                    cmd.CommandText = "PRAGMA synchronous=NORMAL;"; // 성능-안정 타협
                    cmd.ExecuteNonQuery();
                }

                EnsureSchema();
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Open Error\r\n" + ex.ToString());
                throw;
            }
        }

        public void Close()
        {
            if (_conn == null) return;
            if (_conn.State != ConnectionState.Closed) _conn.Close();
            _conn.Dispose();
            _conn = null;
        }

        private bool IsOpen() => _conn != null && _conn.State == ConnectionState.Open;

        /// <summary>
        /// SELECT 결과를 DataSet에 채움 (DataReader -> DataTable.Load())
        /// </summary>
        public bool GetRecords(DataSet ds, string sql)
        {
            if (!IsOpen())
            {
                MessageBox.Show("GetRecords Error: DB not opened");
                return false;
            }

            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    using (var rdr = cmd.ExecuteReader())
                    {
                        var dt = new DataTable();
                        dt.Load(rdr);
                        ds.Clear();
                        ds.Tables.Clear();
                        ds.Tables.Add(dt);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"GetRecords Error\n{ex.Message}");
                return false;
            }
        }


        // ---------------- 공용 DML(INSERT/UPDATE/DELETE) ----------------
        public bool ExecNonQuery(string sql, params SqliteParameter[] parameters)
        {
            if (!IsOpen())
                throw new InvalidOperationException("DB not opened.");

            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    if (parameters != null)
                        foreach (var p in parameters)
                            cmd.Parameters.Add(p);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
                return false;
            }
        }

        public DataTable ExecQuery(string sql, params SqliteParameter[] parameters)
        {
            if (!IsOpen())
                throw new InvalidOperationException("DB not opened.");

            var dt = new DataTable();
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    if (parameters != null)
                        foreach (var p in parameters) cmd.Parameters.Add(p);

                    using (var rdr = cmd.ExecuteReader())
                        dt.Load(rdr);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
            return dt;
        }

        // ========================= 간편 호출: @p0, @p1 ... 자동 바인딩 =========================

        public bool Insert(string sql, params object[] args) => ExecNonQuery(sql, BuildParams(sql, args));
        public bool Update(string sql, params object[] args) => ExecNonQuery(sql, BuildParams(sql, args));
        public bool Delete(string sql, params object[] args) => ExecNonQuery(sql, BuildParams(sql, args));
        public DataTable Select(string sql, params object[] args) => ExecQuery(sql, BuildParams(sql, args));

        /// <summary>
        /// 간편호출용 object[] → @p0,@p1,... 순서대로 SqliteParameter 배열 생성
        /// - SQL에 등장하는 @p\d+ 개수와 args 길이가 다르면 예외로 알려줍니다(사전 오류 감지).
        /// - 값이 null이면 자동으로 DBNull.Value로 치환.
        /// </summary>
        private SqliteParameter[] BuildParams(string sql, object[] args)
        {
            // 1) SQL 내 @p0, @p1 ... 검사 (최대 인덱스로 기대 개수 산정)
            var matches = Regex.Matches(sql ?? string.Empty, @"@p(\d+)");
            int expected = 0;
            foreach (Match m in matches)
            {
                if (int.TryParse(m.Groups[1].Value, out int idx))
                    expected = Math.Max(expected, idx + 1);
            }

            int provided = args?.Length ?? 0;

            // 2) 자리표시자 없는데 값이 넘어온 경우
            if (expected == 0)
            {
                if (provided == 0) return Array.Empty<SqliteParameter>(); // 둘 다 0이면 OK
                throw new ArgumentException("간편호출은 @p0, @p1 ... 자리표시자를 사용해야 합니다.");
            }

            // 3) 자리표시자 개수, 인자 수 불일치
            if (expected != provided)
                throw new ArgumentException($"SQL의 파라미터 수({expected})와 전달된 인자 수({provided})가 다릅니다.");

            // 4) 파라미터 생성
            var list = new List<SqliteParameter>(provided);
            for (int i = 0; i < provided; i++)
                list.Add(new SqliteParameter($"@p{i}", args[i] ?? DBNull.Value));
            return list.ToArray();
        }


        // ========================= 유틸 =========================
        /// <summary>
        /// Null 자동 치환 + 타입/사이즈 지정 가능한 파라미터 헬퍼(세부제어용).
        /// 예) ZSqlite.P("@id", 123, SqliteType.Integer)
        /// </summary>
        public static SqliteParameter P(string name, object value, SqliteType? type = null, int? size = null)
        {
            var p = new SqliteParameter(name, value ?? DBNull.Value);
            if (type.HasValue) p.SqliteType = type.Value;
            if (size.HasValue) p.Size = size.Value;
            return p;
        }


        // ========================= 기존 제공 함수(예: 컬럼 리스트) =========================
        /// <summary>
        /// 특정 테이블의 단일 컬럼 값을 ArrayList로 수집 (기존 시그니처 유지)
        /// </summary>
        public bool GetTableColumnList(string table, string column, ArrayList list)
        {
            var ds = new DataSet();
            string sql = $"SELECT {column} FROM {table}";
            if (GetRecords(ds, sql))
            {
                foreach (DataTable myTable in ds.Tables)
                    foreach (DataRow myRow in myTable.Rows)
                        list.Add(Convert.ToString(myRow[column]));
                return true;
            }
            return false;
        }


        // ========================= 알람 전용 편의 함수들 =========================
        public bool InsertAlarm(int id, string level, string unit, string define, string msg)
        {
            const string sql = @"
                INSERT INTO AlarmHistory
                      (AlarmTime, AlarmID, AlarmLevel, AlarmUnit, AlarmDefine, AlarmMessage)
                VALUES (datetime('now','localtime'), @id, @level, @unit, @define, @msg);";

            return ExecNonQuery(sql,
                P("@id", id, SqliteType.Integer),
                P("@level", level),
                P("@unit", unit),
                P("@define", define),
                P("@msg", msg));
        }

        /// <summary>
        /// ClearTime이 NULL인 레코드에 현재시간으로 일괄 업데이트
        /// </summary>
        public bool Update_AlarmClearTime()
        {
            const string sql = @"
                UPDATE AlarmHistory
                   SET ClearTime = datetime('now','localtime')
                 WHERE ClearTime IS NULL";
            return ExecNonQuery(sql);
        }

        /// <summary>
        /// 오래된 알람 삭제 (기본 31일 이전)
        /// </summary>
        public bool Delete_ExpiredAlarms(int days = 31)
        {
            var cutoff = DateTime.Now.Date.AddDays(-days).AddHours(23).AddMinutes(59).AddSeconds(59);
            const string sql = @"DELETE FROM AlarmHistory WHERE AlarmTime < @cutoff;";

            // SQLite TEXT(ISO8601) 비교를 위해 yyyy-MM-dd HH:mm:ss 로 포맷
            return ExecNonQuery(sql, P("@cutoff", cutoff.ToString("yyyy-MM-dd HH:mm:ss")));
        }


        /// <summary>
        /// 기간 내 알람 조회 (히스토리 화면용)
        /// </summary>
        public DataTable GetAlarmsBetween(DateTime from, DateTime to)
        {
            string t1 = from.ToString("yyyy-MM-dd 00:00:00");
            string t2 = to.ToString("yyyy-MM-dd 23:59:59");

            const string sql = @"
                SELECT AlarmTime, ClearTime, AlarmID, AlarmLevel, AlarmUnit, AlarmDefine, AlarmMessage
                  FROM AlarmHistory
                 WHERE AlarmTime BETWEEN @t1 AND @t2
                 ORDER BY AlarmTime DESC;";

            return ExecQuery(sql, P("@t1", t1), P("@t2", t2));
        }

        // ---------------- 스키마 ----------------
        /// <summary>
        /// 최초 실행 시 테이블/인덱스 생성
        /// - 날짜는 TEXT(ISO8601, 'yyyy-MM-dd HH:mm:ss')로 저장(정렬/필터 유리)
        /// </summary>
        private void EnsureSchema()
        {
            using (var cmd = _conn.CreateCommand())
            {
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS AlarmHistory(
                        Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                        AlarmTime    TEXT    NOT NULL,  -- 'YYYY-MM-DD HH:MM:SS'
                        AlarmID      INTEGER NOT NULL,
                        AlarmLevel   TEXT,
                        AlarmUnit    TEXT,
                        AlarmDefine  TEXT,
                        AlarmMessage TEXT,
                        ClearTime    TEXT
                    );
                    CREATE INDEX IF NOT EXISTS IX_AlarmHistory_Time ON AlarmHistory(AlarmTime);";
                cmd.ExecuteNonQuery();
            }
        }
    }
}
