using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyDVLD
{
    public static class cls_Theme_Helper
    {
        public static readonly Color CanvasBg = Color.FromArgb(18, 21, 28);
        public static readonly Color SurfaceBg = Color.FromArgb(27, 32, 43);
        public static readonly Color InputBg = Color.FromArgb(35, 41, 54);
        public static readonly Color InputBorder = Color.FromArgb(50, 59, 77);
        public static readonly Color AccentBlue = Color.FromArgb(59, 130, 246);
        public static readonly Color AccentBlueHover = Color.FromArgb(37, 99, 235);
        public static readonly Color StatusEmerald = Color.FromArgb(16, 185, 129);
        public static readonly Color StatusAmber = Color.FromArgb(245, 158, 11);
        public static readonly Color StatusCrimson = Color.FromArgb(239, 68, 68);
        public static readonly Color TextPrimary = Color.FromArgb(248, 250, 252);
        public static readonly Color TextInput = Color.FromArgb(241, 245, 249);
        public static readonly Color TextMuted = Color.FromArgb(148, 163, 184);
        public static readonly Color GridLine = Color.FromArgb(42, 49, 64);
        public static readonly Color GridHeaderBg = Color.FromArgb(30, 36, 48);
        public static readonly Color GridRowBg = Color.FromArgb(22, 26, 35);

        public static void ApplyFormTheme(Form form)
        {
            if (form == null) return;
            form.BackColor = CanvasBg;
            form.ForeColor = TextPrimary;
            form.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            _ApplyControlTree(form);
        }

        public static void ApplyUserControlTheme(UserControl control)
        {
            if (control == null) return;
            control.BackColor = SurfaceBg;
            control.ForeColor = TextPrimary;
            control.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            _ApplyControlTree(control);
        }

        private static void _ApplyControlTree(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is DataGridView dgv)
                {
                    ApplyGridTheme(dgv);
                }
                else if (ctrl is GroupBox grp)
                {
                    grp.BackColor = SurfaceBg;
                    grp.ForeColor = TextPrimary;
                }
                else if (ctrl is Panel pnl && pnl.Tag?.ToString() == "card")
                {
                    pnl.BackColor = SurfaceBg;
                    pnl.ForeColor = TextPrimary;
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = InputBg;
                    txt.ForeColor = TextInput;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is ComboBox cmb)
                {
                    cmb.BackColor = InputBg;
                    cmb.ForeColor = TextInput;
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                else if (ctrl is DateTimePicker dtp)
                {
                    dtp.CalendarMonthBackground = SurfaceBg;
                    dtp.CalendarForeColor = TextInput;
                }
                else if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    if (btn.Tag?.ToString() == "primary")
                    {
                        btn.BackColor = AccentBlue;
                        btn.ForeColor = Color.White;
                        btn.FlatAppearance.MouseOverBackColor = AccentBlueHover;
                    }
                    else if (btn.Tag?.ToString() == "success")
                    {
                        btn.BackColor = StatusEmerald;
                        btn.ForeColor = Color.White;
                    }
                    else if (btn.Tag?.ToString() == "danger")
                    {
                        btn.BackColor = StatusCrimson;
                        btn.ForeColor = Color.White;
                    }
                    else if (btn.Tag?.ToString() == "secondary")
                    {
                        btn.BackColor = InputBg;
                        btn.ForeColor = TextPrimary;
                        btn.FlatAppearance.BorderSize = 1;
                        btn.FlatAppearance.BorderColor = InputBorder;
                    }
                }

                if (ctrl.HasChildren)
                    _ApplyControlTree(ctrl);
            }
        }

        public static void ApplyGridTheme(DataGridView dgv)
        {
            if (dgv == null) return;

            dgv.BackgroundColor = GridRowBg;
            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = GridLine;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToResizeRows = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;
            dgv.RowTemplate.Height = 34;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeaderBg;

            dgv.DefaultCellStyle.BackColor = GridRowBg;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(226, 232, 240);
            dgv.DefaultCellStyle.SelectionBackColor = AccentBlueHover;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = SurfaceBg;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(226, 232, 240);
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = AccentBlueHover;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
        }

        public static void ApplyContextMenuTheme(ContextMenuStrip menu)
        {
            if (menu == null) return;
            menu.Renderer = new DarkMenuRenderer();
            menu.BackColor = SurfaceBg;
            menu.ForeColor = TextPrimary;
            menu.ShowImageMargin = false;
        }

        private sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
        {
            public DarkMenuRenderer() : base(new DarkColorTable()) { }
        }

        private sealed class DarkColorTable : ProfessionalColorTable
        {
            public override Color MenuItemSelected => AccentBlueHover;
            public override Color MenuItemBorder => InputBorder;
            public override Color MenuBorder => InputBorder;
            public override Color ToolStripDropDownBackground => SurfaceBg;
            public override Color ImageMarginGradientBegin => SurfaceBg;
            public override Color ImageMarginGradientMiddle => SurfaceBg;
            public override Color ImageMarginGradientEnd => SurfaceBg;
            public override Color SeparatorDark => GridLine;
        }
    }
}
