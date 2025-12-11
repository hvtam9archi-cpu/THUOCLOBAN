using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Windows;
using Application = Autodesk.AutoCAD.ApplicationServices.Application;

// Định danh Font
using Font = System.Drawing.Font;

[assembly: CommandClass(typeof(LoBanCad.LoBanCommands))]

namespace LoBanCad
{
    // =============================================================
    // 1. LOGIC DỮ LIỆU (KHÔNG ĐỔI)
    // =============================================================
    public class LoBanLogic
    {
        public class CungNho { public string Name; public bool IsGood; }
        public class CungLon { public string Name; public bool IsGood; public List<CungNho> Subs; }

        public static List<CungLon> Ruler522 = new List<CungLon>();
        public static List<CungLon> Ruler429 = new List<CungLon>();
        public static List<CungLon> Ruler388 = new List<CungLon>();

        static LoBanLogic() { InitData(); }

        private static void InitData()
        {
            // 52.2cm
            Add522("Quý Nhân", true, "Quyền Lộc", "Trung Tín", "Xác Quan", "Phát Đạt", "Thông Minh");
            Add522("Hiểm Họa", false, "Tán Tài", "Thất Hiếu", "Tai Nạn", "Trường Bệnh", "Thiếu Vong");
            Add522("Thiên Tai", false, "Hoàn Quả", "Ôn Hoàng", "Sát Nhân", "Tác Tặc", "Cô Quả");
            Add522("Thiên Tài", true, "Thi Thơ", "Văn Học", "Thanh Quý", "Tác Lộc", "Thiên Lộc");
            Add522("Nhân Lộc", true, "Trí Tôn", "Phú Quý", "Tiến Bửu", "Thập Thiện", "Văn Chương");
            Add522("Cô Độc", false, "Bạc Nghịch", "Vô Vọng", "Ly Tán", "Tửu Sắc", "Dâm Dục");
            Add522("Thiên Tặc", false, "Phong Tật", "Tù Ngục", "Tự Ải", "Hình Lục", "Đạo Tặc");
            Add522("Tể Tướng", true, "Đại Tài", "Thi Thơ", "Hoạch Tài", "Hiếu Tử", "Quý Tử");

            // 42.9cm
            Add429("Tài", true, "Tài Đức", "Bảo Kho", "Lục Hợp", "Nghênh Phúc");
            Add429("Bệnh", false, "Thoát Tài", "Công Sự", "Chiêu Hình", "Cô Quả");
            Add429("Ly", false, "Trường Khố", "Kiếp Tài", "Quan Quỷ", "Thất Thoát");
            Add429("Nghĩa", true, "Thiêm Đinh", "Ích Lợi", "Quý Tử", "Đại Cát");
            Add429("Quan", true, "Thuận Khoa", "Hoành Tài", "Tiến Ích", "Phú Quý");
            Add429("Kiếp", false, "Tử Biệt", "Thoái Khẩu", "Ly Hương", "Tài Thất");
            Add429("Hại", false, "Tai Chí", "Tử Tuyệt", "Bệnh Lâm", "Khẩu Thiệt");
            Add429("Bản", true, "Tài Chí", "Đăng Khoa", "Tiến Bảo", "Hưng Vượng");

            // 38.8cm
            Add388("Đinh", true, "Phúc Tinh", "Đỗ Đạt", "Tài Vượng", "Đăng Khoa");
            Add388("Hại", false, "Khẩu Thiệt", "Lâm Bệnh", "Tử Tuyệt", "Tai Chí");
            Add388("Vượng", true, "Thiên Đức", "Hỷ Sự", "Tiến Bảo", "Thêm Phúc");
            Add388("Khổ", false, "Thất Thoát", "Quan Quỷ", "Kiếp Tài", "Vô Tự");
            Add388("Nghĩa", true, "Đại Cát", "Tài Vượng", "Ích Lợi", "Thiên Khố");
            Add388("Quan", true, "Phú Quý", "Tiến Bảo", "Hoạch Tài", "Thuận Khoa");
            Add388("Tử", false, "Ly Hương", "Tử Biệt", "Thoát Đinh", "Thất Tài");
            Add388("Hưng", true, "Đăng Khoa", "Quý Tử", "Thêm Đinh", "Hưng Vượng");
            Add388("Thất", false, "Cô Quả", "Lao Chấp", "Công Sự", "Thoát Tài");
            Add388("Tài", true, "Nghênh Phúc", "Lục Hợp", "Tiến Bảo", "Tài Đức");
        }

        private static void Add522(string m, bool g, params string[] s) { AddRuler(Ruler522, m, g, s); }
        private static void Add429(string m, bool g, params string[] s) { AddRuler(Ruler429, m, g, s); }
        private static void Add388(string m, bool g, params string[] s) { AddRuler(Ruler388, m, g, s); }

        private static void AddRuler(List<CungLon> list, string mainName, bool isGood, string[] subNames)
        {
            var main = new CungLon { Name = mainName, IsGood = isGood, Subs = new List<CungNho>() };
            foreach (var s in subNames) main.Subs.Add(new CungNho { Name = s, IsGood = isGood });
            list.Add(main);
        }

        public static (CungLon Main, CungNho Sub) GetInfo(double valMM, int type)
        {
            double cycle = 522.0;
            List<CungLon> data = Ruler522;
            if (type == 2) { cycle = 429.0; data = Ruler429; }
            else if (type == 3) { cycle = 388.0; data = Ruler388; }

            if (valMM < 0) valMM = 0;
            double remainder = valMM % cycle;
            double majorLen = cycle / data.Count;
            int mainIdx = (int)(remainder / majorLen);
            if (mainIdx >= data.Count) mainIdx = 0;
            var mainCung = data[mainIdx];

            double subLen = majorLen / mainCung.Subs.Count;
            double remInMajor = remainder - (mainIdx * majorLen);
            int subIdx = (int)(remInMajor / subLen);
            if (subIdx >= mainCung.Subs.Count) subIdx = mainCung.Subs.Count - 1;

            return (mainCung, mainCung.Subs[subIdx]);
        }
    }

    // =============================================================
    // 2. GIAO DIỆN HIỂN THỊ
    // =============================================================
    public class LoBanControl : UserControl
    {
        private Panel panelGraph;

        // Mode Selection
        private RadioButton radLoBan; // Chế độ thường
        private RadioButton radLoBanCua; // Chế độ cửa

        // Inputs
        private TextBox txtTong;
        private TextBox txtKhung;
        private TextBox txtThongThuy;
        private Label lblTong;
        private Label lblKhung;
        private Label lblThongThuy;

        // Buttons
        private Button btnDoTong;

        private double currentRulerValue = 1260.0;
        private float scale = 4.5f;

        // Styles
        private readonly Font fLabel = new Font("Segoe UI", 8, FontStyle.Regular);
        private readonly Font fInput = new Font("Arial", 9, FontStyle.Bold);
        private readonly Font fMain = new Font("Segoe UI", 8, FontStyle.Bold);
        private readonly Font fSub = new Font("Arial Narrow", 7, FontStyle.Regular);
        private readonly Font fTitle = new Font("Segoe UI", 9, FontStyle.Bold);
        private readonly Font fDesc = new Font("Segoe UI", 8, FontStyle.Italic);
        private readonly Font fRulerNum = new Font("Arial", 7, FontStyle.Bold);

        private readonly Brush bRed = new SolidBrush(Color.FromArgb(231, 76, 60));
        private readonly Brush bBlack = new SolidBrush(Color.FromArgb(50, 50, 50));
        private readonly Brush bWhite = Brushes.White;
        private readonly Pen pWhite = Pens.White;
        private readonly Pen pGoldNeedle = new Pen(Color.FromArgb(255, 180, 0), 2.0f);
        private readonly Pen pRulerDark = new Pen(Color.DimGray, 1.2f);
        private readonly Brush bRulerBg = new SolidBrush(Color.FromArgb(245, 245, 245));

        private bool isDragging = false;
        private int lastMouseX = 0;
        private bool isUpdatingCode = false;

        public LoBanControl() { InitializeComponent(); }

        private void InitializeComponent()
        {
            this.panelGraph = new Panel();
            this.radLoBan = new RadioButton();
            this.radLoBanCua = new RadioButton();

            this.txtTong = new TextBox();
            this.txtKhung = new TextBox();
            this.txtThongThuy = new TextBox();
            this.lblTong = new Label();
            this.lblKhung = new Label();
            this.lblThongThuy = new Label();

            this.btnDoTong = new Button();

            this.panelGraph.Dock = DockStyle.Fill;
            this.panelGraph.BackColor = Color.White;
            typeof(Panel).InvokeMember("DoubleBuffered", System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic, null, panelGraph, new object[] { true });

            // 1. RADIO BUTTONS (Hàng 1)
            this.radLoBan.Parent = this.panelGraph;
            this.radLoBan.Text = "Lỗ Ban (Thường)";
            this.radLoBan.AutoSize = true;
            this.radLoBan.Checked = true;
            this.radLoBan.CheckedChanged += Mode_CheckedChanged;

            this.radLoBanCua.Parent = this.panelGraph;
            this.radLoBanCua.Text = "Lỗ Ban Cửa";
            this.radLoBanCua.AutoSize = true;
            this.radLoBanCua.CheckedChanged += Mode_CheckedChanged;

            // 2. INPUTS (Hàng 2)
            // Tổng
            this.lblTong.Parent = this.panelGraph;
            this.lblTong.Text = "Tổng:";
            this.lblTong.AutoSize = true;
            this.lblTong.Font = fLabel;

            this.txtTong.Parent = this.panelGraph;
            this.txtTong.Text = "2200";
            this.txtTong.Font = fInput;
            this.txtTong.BorderStyle = BorderStyle.FixedSingle;
            this.txtTong.Size = new Size(55, 23);
            this.txtTong.TextAlign = HorizontalAlignment.Center;
            this.txtTong.TextChanged += TxtTong_TextChanged;

            // Khung
            this.lblKhung.Parent = this.panelGraph;
            this.lblKhung.Text = "Khung:";
            this.lblKhung.AutoSize = true;
            this.lblKhung.Font = fLabel;
            this.lblKhung.Visible = false; // Mặc định ẩn

            this.txtKhung.Parent = this.panelGraph;
            this.txtKhung.Text = "60";
            this.txtKhung.Font = fInput;
            this.txtKhung.BorderStyle = BorderStyle.FixedSingle;
            this.txtKhung.Size = new Size(35, 23);
            this.txtKhung.TextAlign = HorizontalAlignment.Center;
            this.txtKhung.TextChanged += TxtKhung_TextChanged;
            this.txtKhung.Visible = false; // Mặc định ẩn

            // Thông Thủy
            this.lblThongThuy.Parent = this.panelGraph;
            this.lblThongThuy.Text = "Th.Thủy:";
            this.lblThongThuy.AutoSize = true;
            this.lblThongThuy.Font = fLabel;
            this.lblThongThuy.Visible = false; // Mặc định ẩn

            this.txtThongThuy.Parent = this.panelGraph;
            this.txtThongThuy.Text = "2140";
            this.txtThongThuy.Font = fInput;
            this.txtThongThuy.BorderStyle = BorderStyle.FixedSingle;
            this.txtThongThuy.Size = new Size(55, 23);
            this.txtThongThuy.TextAlign = HorizontalAlignment.Center;
            this.txtThongThuy.BackColor = Color.WhiteSmoke;
            this.txtThongThuy.TextChanged += TxtThongThuy_TextChanged;
            this.txtThongThuy.Visible = false; // Mặc định ẩn

            // 3. BUTTON (Hàng 2 - Cuối cùng)
            this.btnDoTong.Parent = this.panelGraph;
            this.btnDoTong.Text = "Đo CAD (Tổng)";
            this.btnDoTong.Size = new Size(100, 23);
            this.btnDoTong.FlatStyle = FlatStyle.System;
            this.btnDoTong.Cursor = Cursors.Hand;
            this.btnDoTong.Click += BtnDoTong_Click;

            // Events
            this.panelGraph.Paint += PanelGraph_Paint;
            this.panelGraph.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { isDragging = true; lastMouseX = e.X; panelGraph.Cursor = Cursors.NoMoveHoriz; } };
            this.panelGraph.MouseUp += (s, e) => { isDragging = false; panelGraph.Cursor = Cursors.Default; };
            this.panelGraph.MouseMove += PanelGraph_MouseMove;
            this.panelGraph.MouseWheel += PanelGraph_MouseWheel;
            this.panelGraph.Resize += PanelGraph_Resize;

            this.Controls.Add(panelGraph);

            // Tính toán ban đầu
            Mode_CheckedChanged(null, null);
        }

        // --- VISIBILITY LOGIC ---
        private void Mode_CheckedChanged(object sender, EventArgs e)
        {
            bool isDoorMode = radLoBanCua.Checked;

            // Ẩn/Hiện Khung & Thông Thủy
            lblKhung.Visible = isDoorMode;
            txtKhung.Visible = isDoorMode;
            lblThongThuy.Visible = isDoorMode;
            txtThongThuy.Visible = isDoorMode;

            // Recalculate để update vị trí thước
            RecalculateValues("ModeChange");

            // Trigger layout lại
            PanelGraph_Resize(null, null);
        }

        // --- CALCULATION LOGIC ---
        private void TxtTong_TextChanged(object sender, EventArgs e) { if (!isUpdatingCode) RecalculateValues("Tong"); }
        private void TxtKhung_TextChanged(object sender, EventArgs e) { if (!isUpdatingCode) RecalculateValues("Khung"); }
        private void TxtThongThuy_TextChanged(object sender, EventArgs e) { if (!isUpdatingCode) RecalculateValues("ThongThuy"); }

        private void RecalculateValues(string source)
        {
            isUpdatingCode = true;
            try
            {
                double vTong = double.TryParse(txtTong.Text, out double t) ? t : 0;
                double vKhung = double.TryParse(txtKhung.Text, out double k) ? k : 0;
                double vThongThuy = double.TryParse(txtThongThuy.Text, out double tt) ? tt : 0;

                if (radLoBan.Checked)
                {
                    // Chế độ Lỗ Ban Thường: Thước chạy theo TỔNG
                    currentRulerValue = vTong;
                }
                else // Chế độ Cửa
                {
                    if (source == "Tong" || source == "Khung" || source == "ModeChange")
                    {
                        vThongThuy = vTong - vKhung;
                        if (vThongThuy < 0) vThongThuy = 0;
                        txtThongThuy.Text = vThongThuy.ToString("0");
                    }
                    else if (source == "ThongThuy")
                    {
                        vTong = vThongThuy + vKhung;
                        txtTong.Text = vTong.ToString("0");
                    }
                    // Chế độ Cửa: Thước chạy theo THÔNG THỦY (Lọt lòng)
                    currentRulerValue = vThongThuy;
                }
                panelGraph.Invalidate();
            }
            finally { isUpdatingCode = false; }
        }

        // --- LAYOUT LOGIC ---
        private void PanelGraph_Resize(object sender, EventArgs e)
        {
            if (panelGraph.Width == 0) return;

            int centerX = panelGraph.Width / 2;
            int topY = 5;

            // 1. Radio Buttons (Centered)
            int radioGap = 20;
            int totalRadioW = radLoBan.Width + radioGap + radLoBanCua.Width;
            int startXRadio = (panelGraph.Width - totalRadioW) / 2;

            radLoBan.Location = new Point(startXRadio, topY);
            radLoBanCua.Location = new Point(radLoBan.Right + radioGap, topY);

            // 2. Inputs & Button
            int row2Y = topY + 28;
            int gap = 3;
            int sectionGap = 10;

            // Tính toán width dựa trên việc hiện hay ẩn
            int wTong = lblTong.Width + gap + txtTong.Width;
            int wKhung = (txtKhung.Visible) ? lblKhung.Width + gap + txtKhung.Width + sectionGap : 0;
            int wThongThuy = (txtThongThuy.Visible) ? lblThongThuy.Width + gap + txtThongThuy.Width + sectionGap : 0;
            int wBtn = btnDoTong.Width;

            int totalRow2W = wTong + sectionGap + wKhung + wThongThuy + wBtn;
            int curX = (panelGraph.Width - totalRow2W) / 2;

            // Place Tổng
            lblTong.Location = new Point(curX, row2Y + 4);
            txtTong.Location = new Point(lblTong.Right + gap, row2Y);
            curX = txtTong.Right + sectionGap;

            // Place Khung (Nếu hiện)
            if (txtKhung.Visible)
            {
                lblKhung.Location = new Point(curX, row2Y + 4);
                txtKhung.Location = new Point(lblKhung.Right + gap, row2Y);
                curX = txtKhung.Right + sectionGap;
            }

            // Place Thông Thủy (Nếu hiện)
            if (txtThongThuy.Visible)
            {
                lblThongThuy.Location = new Point(curX, row2Y + 4);
                txtThongThuy.Location = new Point(lblThongThuy.Right + gap, row2Y);
                curX = txtThongThuy.Right + sectionGap;
            }

            // Place Button (Luôn hiện)
            btnDoTong.Location = new Point(curX, row2Y);
        }

        // --- INTERACTION ---
        private void PanelGraph_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                int delta = e.X - lastMouseX;
                currentRulerValue -= (delta / scale);
                if (currentRulerValue < 0) currentRulerValue = 0;
                lastMouseX = e.X;

                isUpdatingCode = true;
                double vKhung = double.TryParse(txtKhung.Text, out double k) ? k : 0;

                if (radLoBan.Checked)
                {
                    // Chế độ thường: Kéo thước -> Update Tổng
                    txtTong.Text = currentRulerValue.ToString("0");
                }
                else
                {
                    // Chế độ Cửa: Kéo thước -> Update Thông Thủy -> Tính ngược ra Tổng
                    txtThongThuy.Text = currentRulerValue.ToString("0");
                    txtTong.Text = (currentRulerValue + vKhung).ToString("0");
                }

                isUpdatingCode = false;
                panelGraph.Invalidate();
            }
        }

        private void PanelGraph_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0) scale += 0.5f;
            else scale -= 0.5f;
            if (scale < 1.0f) scale = 1.0f;
            if (scale > 15.0f) scale = 15.0f;
            panelGraph.Invalidate();
        }

        private void BtnDoTong_Click(object sender, EventArgs e)
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;
            this.panelGraph.Focus();

            using (doc.LockDocument())
            {
                Editor ed = doc.Editor;
                PromptEntityOptions peo = new PromptEntityOptions("\nChọn Line/Polyline/Rect: ");
                peo.SetRejectMessage("\nChỉ chọn Line hoặc Polyline.");
                peo.AddAllowedClass(typeof(Line), true);
                peo.AddAllowedClass(typeof(Polyline), true);

                PromptEntityResult per = ed.GetEntity(peo);
                double val = 0;

                if (per.Status == PromptStatus.OK)
                {
                    using (Transaction tr = doc.TransactionManager.StartTransaction())
                    {
                        Entity ent = (Entity)tr.GetObject(per.ObjectId, OpenMode.ForRead);
                        if (ent is Line line) val = line.Length;
                        else if (ent is Polyline pl)
                        {
                            if (pl.Closed && pl.NumberOfVertices == 4)
                            {
                                double maxSeg = 0;
                                for (int i = 0; i < pl.NumberOfVertices; i++)
                                {
                                    double segLen = pl.GetLineSegment2dAt(i).Length;
                                    if (segLen > maxSeg) maxSeg = segLen;
                                }
                                val = maxSeg;
                            }
                            else val = pl.Length;
                        }
                        tr.Commit();
                    }
                }
                else
                {
                    PromptDistanceOptions pdo = new PromptDistanceOptions("\nHoặc chọn 2 điểm: ");
                    PromptDoubleResult pdr = ed.GetDistance(pdo);
                    if (pdr.Status == PromptStatus.OK) val = pdr.Value;
                    else return;
                }

                // Điền vào ô TỔNG
                isUpdatingCode = true;
                txtTong.Text = val.ToString("0");
                isUpdatingCode = false;

                // Kích hoạt tính toán
                RecalculateValues("Tong");
            }
        }

        // --- DRAWING ---
        private void PanelGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int w = panelGraph.Width;
            int h = panelGraph.Height;
            int cx = w / 2;

            // Header height
            int headerH = 65;
            int rowSpace = 75;
            int row1_Y = headerH + 5;
            int row2_Y = row1_Y + rowSpace;
            int row3_Y = row2_Y + rowSpace;

            DrawRow(g, 1, "52.2cm (Thông Thủy)", "Cửa đi, Cửa sổ", row1_Y, cx);
            DrawRow(g, 2, "42.9cm (Dương Trạch)", "Bếp, Nội thất", row2_Y, cx);
            DrawRow(g, 3, "38.8cm (Âm Phần)", "Bàn thờ, Mộ", row3_Y, cx);

            DrawMM(g, cx, h - 35, w);

            g.DrawLine(pGoldNeedle, cx, 0, cx, h);
        }

        private void DrawRow(Graphics g, int type, string title, string sub, int y, int cx)
        {
            g.DrawString(title, fTitle, Brushes.Black, 5, y);
            g.DrawString(sub, fDesc, Brushes.DimGray, 5, y + 16);

            int rulerY = y + 32;
            int hMain = 20;
            int hSub = 20;

            double range = (panelGraph.Width / 2) / scale;
            double start = currentRulerValue - range; if (start < 0) start = 0;
            double end = currentRulerValue + range;

            double cycle = (type == 1) ? 522 : (type == 2 ? 429 : 388);
            var dataList = (type == 1) ? LoBanLogic.Ruler522 : (type == 2 ? LoBanLogic.Ruler429 : LoBanLogic.Ruler388);
            double mainLen = cycle / dataList.Count;

            int idxStart = (int)(start / mainLen);
            int idxEnd = (int)(end / mainLen) + 1;

            StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap
            };

            for (int i = idxStart; i <= idxEnd; i++)
            {
                double xMainStart = i * mainLen;
                double xMainEnd = (i + 1) * mainLen;
                int dataIdx = i % dataList.Count;
                var cungLon = dataList[dataIdx];

                float sX1 = (float)(cx + (xMainStart - currentRulerValue) * scale);
                float sX2 = (float)(cx + (xMainEnd - currentRulerValue) * scale);
                float wRect = sX2 - sX1;

                Brush b = cungLon.IsGood ? bRed : bBlack;

                RectangleF rectMain = new RectangleF(sX1, rulerY, wRect, hMain);
                g.FillRectangle(b, rectMain);
                g.DrawRectangle(pWhite, sX1, rulerY, wRect, hMain);

                if (wRect > 20) g.DrawString(cungLon.Name, fMain, bWhite, rectMain, sf);

                double subLen = mainLen / cungLon.Subs.Count;
                for (int j = 0; j < cungLon.Subs.Count; j++)
                {
                    double xSubStart = xMainStart + j * subLen;
                    double xSubEnd = xSubStart + subLen;

                    float ssX1 = (float)(cx + (xSubStart - currentRulerValue) * scale);
                    float ssX2 = (float)(cx + (xSubEnd - currentRulerValue) * scale);
                    float swRect = ssX2 - ssX1;

                    RectangleF rectSub = new RectangleF(ssX1, rulerY + hMain, swRect, hSub);
                    g.FillRectangle(b, rectSub);
                    g.DrawRectangle(pWhite, ssX1, rulerY + hMain, swRect, hSub);

                    if (swRect > 2) g.DrawString(cungLon.Subs[j].Name, fSub, bWhite, rectSub, sf);
                }
            }
        }

        private void DrawMM(Graphics g, int cx, int y, int w)
        {
            g.FillRectangle(bRulerBg, 0, y, w, 40);
            g.DrawLine(Pens.Gray, 0, y, w, y);

            double range = (w / 2) / scale;
            int start = ((int)(currentRulerValue - range) / 10) * 10;
            int end = (int)(currentRulerValue + range);

            for (int i = start; i <= end; i += 10)
            {
                float x = (float)(cx + (i - currentRulerValue) * scale);
                int h = (i % 100 == 0) ? 10 : 5;
                g.DrawLine(pRulerDark, x, y, x, y + h);
                if (i % 100 == 0) g.DrawString(i.ToString(), fRulerNum, Brushes.DimGray, x - 10, y + 12);
            }
        }
    }

    public class LoBanCommands
    {
        static PaletteSet _ps = null;
        static LoBanControl _ctrl = null;

        [CommandMethod("ShowLoBan")]
        public void ShowLoBanPalette()
        {
            if (_ps == null)
            {
                _ps = new PaletteSet("Thước Lỗ Ban Pro")
                {
                    Style = PaletteSetStyles.ShowPropertiesMenu | PaletteSetStyles.ShowAutoHideButton | PaletteSetStyles.ShowCloseButton,
                    MinimumSize = new Size(350, 150)
                };

                _ctrl = new LoBanControl();
                _ps.Add("Tra Cứu", _ctrl);
            }
            _ps.Visible = true;
        }
    }
}