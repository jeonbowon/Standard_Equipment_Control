using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrimControl.Common;
using XCommonLib.Drivers;

namespace TrimControl.Forms
{
    public partial class MaintenanceDioForm : Form
    {
        private bool _isShown;
        private Image _imgOn;
        private Image _imgOff;

        private int _inputPage = 1;
        private int _outputPage = 1;

        private const int IOsPerModule = 32;
        public MaintenanceDioForm()
        {
            InitializeComponent();
                        
            SetDoubleBuffered(gridInput);
            SetDoubleBuffered(gridOutput);

            InitImages();
            InitInputGrid();
            InitOutputGrid();

            RefreshInputPage(_inputPage);
            RefreshOutputPage(_outputPage);

            timerUIUpdate.Tick += delegate
            {
                UpdateInputStatuses(_inputPage);
                UpdateOutputStatuses(_outputPage);
            };
        }

        private static void SetDoubleBuffered(DataGridView grid)
        {
            try
            {
                typeof(DataGridView)
                    .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(grid, true, null);
            }
            catch { /* 일부 환경에서 막힐 수 있음 → 무시 */ }
        }

        private void InitImages()
        {
            try
            {
                var baseDir = Application.StartupPath;
                var onPath = Path.Combine(baseDir, "Image", "Led_Lamp_On.gif");
                var offPath = Path.Combine(baseDir, "Image", "Led_Lamp_Off.gif");

                _imgOn = File.Exists(onPath) ? MakeTransparent(Image.FromFile(onPath)) : CreateFallbackOn();
                _imgOff = File.Exists(offPath) ? MakeTransparent(Image.FromFile(offPath)) : CreateFallbackOff();
            }
            catch
            {
                _imgOn = _imgOn ?? CreateFallbackOn();
                _imgOff = _imgOff ?? CreateFallbackOff();
            }
        }

        private static Image MakeTransparent(Image img)
        {
            var bmp = new Bitmap(img);
            bmp.MakeTransparent(Color.White);
            img.Dispose();
            return bmp;
        }

        private static Image CreateFallbackOn()
        {
            var bmp = new Bitmap(16, 16);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (var b = new SolidBrush(Color.LimeGreen))
                    g.FillEllipse(b, 1, 1, 14, 14);
                g.DrawEllipse(Pens.DarkGreen, 1, 1, 14, 14);
            }
            return bmp;
        }

        private static Image CreateFallbackOff()
        {
            var bmp = new Bitmap(16, 16);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (var b = new SolidBrush(Color.Silver))
                    g.FillEllipse(b, 1, 1, 14, 14);
                g.DrawEllipse(Pens.Gray, 1, 1, 14, 14);
            }
            return bmp;
        }

        private void InitInputGrid()
        {
            ApplyGridStyle(gridInput);
            gridInput.Rows.Clear();
            gridInput.Rows.Add(IOsPerModule);
            RefreshInputPage(1);
        }

        private void InitOutputGrid()
        {
            ApplyGridStyle(gridOutput);
            gridOutput.Rows.Clear();
            gridOutput.Rows.Add(IOsPerModule);
            RefreshOutputPage(1);
            gridOutput.CellMouseClick += GridOutput_CellMouseClick;
        }

        private static void ApplyGridStyle(DataGridView grid)
        {
            grid.RowHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font("Tahoma", 10);
            grid.MultiSelect = false;
            foreach (DataGridViewColumn column in grid.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid.RowHeadersDefaultCellStyle.SelectionBackColor = Color.Transparent;
        }

        private static int TotalPages(int total, int size)
        {
            if (size <= 0) return 0;
            return (total + size - 1) / size;
        }

        private static void PageRange(int page, int total, int size, out int start, out int end)
        {
            start = (page - 1) * size;           // 포함
            end = Math.Min(start + size, total); // 미포함
        }

        private void RefreshInputPage(int page)
        {
            var dio = ZMainController.Instance.xDio;
            var pages = TotalPages(dio.InputCount, IOsPerModule);
            if (pages <= 0) { gridInput.Rows.Clear(); lblInputPageIndex.Text = "0/0"; return; }

            if (page < 1) page = 1;
            if (page > pages) page = pages;
            _inputPage = page;

            int start, end;
            PageRange(_inputPage, dio.InputCount, IOsPerModule, out start, out end);

            EnsureRowCount(gridInput, IOsPerModule);

            for (int row = 0; row < IOsPerModule; row++)
            {
                int idx = start + row;
                if (idx < end)
                {
                    var item = dio.Items[idx];
                    gridInput.Rows[row].Visible = true;
                    gridInput.Rows[row].Cells["InputStatus"].Value = dio[idx] ? _imgOn : _imgOff;
                    gridInput.Rows[row].Cells["InputIndex"].Value = item.Index;
                    gridInput.Rows[row].Cells["InputLabel"].Value = item.LabelName;
                    gridInput.Rows[row].Cells["InputName"].Value = item.Name;
                    gridInput.Rows[row].Cells["InputContact"].Value = item.ContactType == ContactType.NormalOpen ? "A" : "B";
                }
                else
                {
                    gridInput.Rows[row].Visible = false;
                }
            }

            lblInputPageIndex.Text = _inputPage.ToString() + "/" + pages.ToString();
        }

        private void RefreshOutputPage(int page)
        {
            var dio = ZMainController.Instance.xDio;
            var pages = TotalPages(dio.OutputCount, IOsPerModule);
            if (pages <= 0) { gridOutput.Rows.Clear(); lblOutputPageIndex.Text = "0/0"; return; }

            if (page < 1) page = 1;
            if (page > pages) page = pages;
            _outputPage = page;

            int start, end;
            PageRange(_outputPage, dio.OutputCount, IOsPerModule, out start, out end);

            int baseIdx = dio.InputCount;

            EnsureRowCount(gridOutput, IOsPerModule);

            for (int row = 0; row < IOsPerModule; row++)
            {
                int idx = baseIdx + start + row;
                if (idx < baseIdx + end)
                {
                    var item = dio.Items[idx];
                    gridOutput.Rows[row].Visible = true;
                    gridOutput.Rows[row].Cells["OutputStatus"].Value = dio[idx] ? _imgOn : _imgOff;
                    gridOutput.Rows[row].Cells["OutputIndex"].Value = item.Index;
                    gridOutput.Rows[row].Cells["OutputLabel"].Value = item.LabelName;
                    gridOutput.Rows[row].Cells["OutputName"].Value = item.Name;
                    gridOutput.Rows[row].Cells["OutputContact"].Value = item.ContactType == ContactType.NormalOpen ? "A" : "B";
                }
                else
                {
                    gridOutput.Rows[row].Visible = false;
                }
            }

            lblOutputPageIndex.Text = _outputPage.ToString() + "/" + pages.ToString();
        }

        private static void EnsureRowCount(DataGridView grid, int count)
        {
            if (grid.Rows.Count < IOsPerModule)
                grid.Rows.Add(IOsPerModule - grid.Rows.Count);
        }

        private void UpdateInputStatuses(int page)
        {
            var dio = ZMainController.Instance.xDio;
            var pages = TotalPages(dio.InputCount, IOsPerModule);
            if (pages <= 0) return;

            int start, end;
            PageRange(page, dio.InputCount, IOsPerModule, out start, out end);

            for (int row = 0; row < IOsPerModule; row++)
            {
                int idx = start + row;
                if (idx < end && gridInput.Rows[row].Visible)
                    gridInput.Rows[row].Cells["InputStatus"].Value = dio[idx] ? _imgOn : _imgOff;
            }
        }

        private void UpdateOutputStatuses(int page)
        {
            var dio = ZMainController.Instance.xDio;
            var pages = TotalPages(dio.OutputCount, IOsPerModule);
            if (pages <= 0) return;

            int start, end;
            PageRange(page, dio.OutputCount, IOsPerModule, out start, out end);
            int baseIdx = dio.InputCount;

            for (int row = 0; row < IOsPerModule; row++)
            {
                int idx = baseIdx + start + row;
                if (idx < baseIdx + end && gridOutput.Rows[row].Visible)
                    gridOutput.Rows[row].Cells["OutputStatus"].Value = dio[idx] ? _imgOn : _imgOff;
            }
        }

        private void GridOutput_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (gridOutput.Columns[e.ColumnIndex].Name != "OutputStatus") return;

            var dio = ZMainController.Instance.xDio;

            int start, end;
            PageRange(_outputPage, dio.OutputCount, IOsPerModule, out start, out end);
            int offsetRow = e.RowIndex;
            if (offsetRow >= IOsPerModule) return;

            int absIdx = dio.InputCount + start + offsetRow;
            if (absIdx < dio.InputCount || absIdx >= dio.InputCount + dio.OutputCount) return;

            dio[absIdx] = !dio[absIdx];
            gridOutput.Rows[offsetRow].Cells["OutputStatus"].Value = dio[absIdx] ? _imgOn : _imgOff;
        }

        private void buttonInputFirst_Click(object sender, EventArgs e) { RefreshInputPage(1); }
        private void buttonInputPrev_Click(object sender, EventArgs e) { var p = TotalPages(ZMainController.Instance.xDio.InputCount, IOsPerModule); if (p > 0) RefreshInputPage(Math.Max(1, _inputPage - 1)); }
        private void buttonInputNext_Click(object sender, EventArgs e) { var p = TotalPages(ZMainController.Instance.xDio.InputCount, IOsPerModule); if (p > 0) RefreshInputPage(Math.Min(p, _inputPage + 1)); }
        private void buttonInputLast_Click(object sender, EventArgs e) { var p = TotalPages(ZMainController.Instance.xDio.InputCount, IOsPerModule); if (p > 0) RefreshInputPage(p); }

        private void buttonOutputFirst_Click(object sender, EventArgs e) { RefreshOutputPage(1); }
        private void buttonOutputPrev_Click(object sender, EventArgs e) { var p = TotalPages(ZMainController.Instance.xDio.OutputCount, IOsPerModule); if (p > 0) RefreshOutputPage(Math.Max(1, _outputPage - 1)); }
        private void buttonOutputNext_Click(object sender, EventArgs e) { var p = TotalPages(ZMainController.Instance.xDio.OutputCount, IOsPerModule); if (p > 0) RefreshOutputPage(Math.Min(p, _outputPage + 1)); }
        private void buttonOutputLast_Click(object sender, EventArgs e) { var p = TotalPages(ZMainController.Instance.xDio.OutputCount, IOsPerModule); if (p > 0) RefreshOutputPage(p); }

        private void MaintenanceDioForm_Shown(object sender, EventArgs e)
        {
            if (_isShown) return;
            _isShown = true;
            timerUIUpdate.Enabled = true;
        }

        private void timerUIUpdate_Tick(object sender, EventArgs e)
        {
            UpdateInputStatuses(_inputPage);
            UpdateOutputStatuses(_outputPage);
        }
    }
}
