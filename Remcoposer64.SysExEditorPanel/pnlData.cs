using Remcoposer64.Common;
using Remcoposer64.Common.Render;
using System.ComponentModel;

namespace Remcoposer64.SysExEditorPanel
{
    public class pnlData : Panel
    {
        protected IGraph graph;
        protected int pxFontHeight { get; private set; }

        public Setting Setting { get; private set; } = null;
        public CursorInfo cursor { get; private set; } = null;

        
        private byte[] data = [];

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public byte[] Data
        {
            get => data;
            set
            {
                data = value ?? [];
                Invalidate();
            }
        }

        protected bool IsReady =>
            graph != null
            && Setting != null;

        public virtual void SetContext(Setting setting, CursorInfo cursor)
        {
            Setting = setting;
            this.cursor = cursor;

            this.pxFontHeight = Setting.common.FontSize;

            CreateGraph();

            Invalidate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            CreateGraph();
        }

        protected void CreateGraph()
        {
            if (!IsHandleCreated)
                return;

            if (Setting == null)
                return;

            graph?.Dispose();

            graph = Setting.common.GraphType
                == Setting.GraphType.GDI
                ? new GraphGDI(Handle)
                : new GraphVortice(Handle);

            graph.SetFontSize(pxFontHeight);

        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // 何もしない
        }

        protected sealed override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (!IsReady)
                return;

            BeforeRender();

            Render();

            AfterRender();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (graph == null)
                return;
            graph?.Resize(
                ClientRectangle.Width, ClientRectangle.Height);
        }

        protected void BeforeRender()
        {
            graph.BeginPaint(new System.Drawing.Rectangle(0, 0, this.Width, this.Height));
        }

        protected void AfterRender()
        {
            graph.EndPaint();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                graph?.Dispose();
                graph = null;
            }

            base.Dispose(disposing);
        }

        public int rowDataCount = 1;

        protected void Render()
        {
            int cursorIndex = cursor.Index;

            Point pos = new Point(0, 0);
            Color fg = Color.Empty;
            Color bg = Color.Empty;

            graph.BackColor = Color.Black;
            graph.FillRectangle(0, 0, Width, Height);

            // ヘッダ
            pos.X = 0;
            pos.Y = 0;
            fg = Color.LightGoldenrodYellow;
            bg = Color.DarkBlue;
            graph.DrawString("(H) :", ref pos, fg, bg);
            pos.X = pxFontHeight * 5;
            pos.Y = 0;
            int i;
            for (i = 0; i < 16; i++)
            {
                if (pos.X + pxFontHeight * 2 > Width)
                {
                    break;
                }
                graph.DrawString($"+{i:X1} ", ref pos, fg, bg);
            }
            rowDataCount = i;
            graph.DrawLine(0, pxFontHeight - 1, Width, pxFontHeight - 1, fg);

            // アドレス , データ
            pos.X = 0;
            pos.Y = pxFontHeight;
            int Adr = 0;
            if (Data != null)
            {
                fg = Color.WhiteSmoke;
                bg = Color.Black;
                graph.DrawString($"{Adr:X4}:", ref pos, fg, bg);
                foreach (var d in Data)
                {
                    if (pos.X + pxFontHeight * 2 > Width)
                    {
                        pos.X = 0;
                        pos.Y += pxFontHeight;
                        fg = Color.WhiteSmoke;
                        bg = Color.Black;
                        graph.DrawString($"{Adr:X4}:", ref pos, fg, bg);
                    }

                    bool cursorDisp = false;
                    if (Adr == cursorIndex)
                    {
                        cursorDisp = true;
                    }

                    int curX = pos.X - 2;
                    string sd;
                    bool isIns = (cursorDisp && !cursor.isInsMode);
                    switch (d)
                    {
                        case 0x80:
                            fg = isIns ? Color.Black : Color.Black;
                            bg = isIns ? Color.Yellow : Color.Gray;
                            //graph.DrawLine(pos.X - 1, pos.Y, pos.X - 1, pos.Y + pxFontHeight - 1, bg);
                            sd = "GT";
                            break;
                        case 0x81:
                            fg = isIns ? Color.Black : Color.Black;
                            bg = isIns ? Color.Yellow : Color.Gray;
                            //graph.DrawLine(pos.X - 1, pos.Y, pos.X - 1, pos.Y + pxFontHeight - 1, bg);
                            sd = "Vl";
                            break;
                        case 0x82:
                            fg = isIns ? Color.Black : Color.Black;
                            bg = isIns ? Color.Yellow : Color.Gray;
                            //graph.DrawLine(pos.X - 1, pos.Y, pos.X - 1, pos.Y + pxFontHeight - 1, bg);
                            sd = "Ch";
                            break;
                        case 0x83:
                            fg = isIns ? Color.Black : Color.Black;
                            bg = isIns ? Color.Yellow : Color.Gray;
                            //graph.DrawLine(pos.X - 1, pos.Y, pos.X - 1, pos.Y + pxFontHeight - 1, bg);
                            sd = "CS";
                            break;
                        case 0x84:
                            fg = isIns ? Color.Black : Color.Black;
                            bg = isIns ? Color.Yellow : Color.Gray;
                            //graph.DrawLine(pos.X - 1, pos.Y, pos.X - 1, pos.Y + pxFontHeight - 1, bg);
                            sd = "SS";
                            break;
                        default:
                            fg = isIns ? Color.Black : Color.WhiteSmoke;
                            bg = isIns ? Color.Yellow : Color.Black;
                            sd = (cursorDisp && cursor.Editting) ? $"{d:X1}_" : $"{d:X2}";
                            break;
                    }

                    graph.DrawString(sd, ref pos, fg, bg);

                    if (cursorDisp && cursor.isInsMode)
                    {
                        bg = Color.Yellow;
                        graph.BackColor = bg;
                        graph.FillRectangle( curX, pos.Y+pxFontHeight-3, pxFontHeight * 2 + 4, 3);
                    }

                    pos.X += pxFontHeight;
                    Adr++;
                }
            }

            // カーソル表示
            if (cursorIndex == Data.Length)
            {
                int cursorX = cursorIndex % rowDataCount;
                int cursorY = cursorIndex / rowDataCount;
                if (cursor.isInsMode)
                {
                    pos.X = pxFontHeight * 5 + cursorX * pxFontHeight * 3 - 2;
                    pos.Y = pxFontHeight * 2 - 2 + cursorY * pxFontHeight;
                    bg = Color.Yellow;
                    graph.BackColor = bg;
                    graph.FillRectangle(pos.X, pos.Y, pxFontHeight * 2 + 4, 3);
                }
                else
                {
                    pos.X = pxFontHeight * 5 + cursorX * pxFontHeight * 3 - 2;
                    pos.Y = pxFontHeight * 1 + cursorY * pxFontHeight;
                    bg = Color.Yellow;
                    graph.BackColor = bg;
                    graph.FillRectangle(pos.X, pos.Y, pxFontHeight * 2 + 4, pxFontHeight);
                }
            }
        }

    }
}
