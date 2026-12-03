using Remcoposer64.Common;
using Remcoposer64.Common.Render;
using System.ComponentModel;

namespace Remcoposer64.SysExEditorPanel
{
    public class pnlData : Panel
    {
        private bool mouseSelecting;

        protected IGraph graph;
        protected int pxFontHeight { get; private set; }

        public Setting Setting { get; private set; } = null;
        public CursorInfo cursor { get; private set; } = null;

        public int rowDataCount = 1;

        private static Color[] fgs = [
            // Special
            Color.Black, Color.Black,   
            // default
            Color.Black, Color.WhiteSmoke,
        ];

        private static Color[] bgs = [
            // Special
            Color.Yellow, Color.Gray,   
            // default
            Color.Yellow, Color.Black,
        ];

        private static string[] val = ["GT", "Vl", "Ch", "CS", "SS"];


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


        public event EventHandler<SysExChangeValueArgs> ChangeValue;


        public pnlData()
        {
            SetStyle(
                ControlStyles.Selectable,
                true);

            TabStop = true;
        }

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


        protected void Render()
        {
            Point pos = new(0, 0);
            Color fg;
            Color bg;

            graph.BackColor = Color.Black;
            graph.FillRectangle(0, 0, Width, Height);

            // ヘッダ
            DrawHeader();

            // アドレス , データ
            pos.X = 0;
            pos.Y = pxFontHeight;
            int Adr = 0;
            if (Data != null)
            {
                DrawAddress(ref pos, Adr);
                int cnt = 0;
                foreach (var d in Data)
                {
                    if (pos.X + pxFontHeight * 2 > Width || cnt>15)
                    {
                        cnt = 0;
                        pos.X = 0;
                        pos.Y += pxFontHeight;
                        DrawAddress(ref pos, Adr);
                    }

                    bool cursorDisp = (Adr == cursor.Index);

                    bool selected =
                        cursor.HasSelection
                        && Adr >= cursor.SelectionMin
                        && Adr <= cursor.SelectionMax;

                    int curX = pos.X - 2;
                    bool isIns = (cursorDisp && !cursor.isInsMode);
                    int c = (isIns ? 0 : 1) + ((d >= 0x80 && d <= 0x84) ? 0 : 2);
                    fg = fgs[c];
                    bg = bgs[c];


                    if (selected)
                    {
                        if (Focused)
                        {
                            fg = Color.Black;
                            bg = Color.White;
                        }
                        else
                        {
                            fg = Color.Black;
                            bg = Color.Gray;
                        }
                    }
                    else if (!Focused)
                    {
                        fg = Color.Black;
                        bg = Color.DimGray;
                    }

                    string sd;
                    if (d >= 0x80 && d <= 0x84) sd = val[d - 0x80];
                    else sd = (cursorDisp && cursor.Editting) ? $"{d:X1}_" : $"{d:X2}";
                    graph.DrawString(sd, ref pos, fg, bg);

                    if (cursorDisp && cursor.isInsMode)
                    {
                        bg = Color.Yellow;
                        if (!Focused)
                        {
                            bg = Color.DimGray;
                        }
                        graph.BackColor = bg;
                        graph.FillRectangle(curX, pos.Y + pxFontHeight - 3, pxFontHeight * 2 + 4, 3);
                    }

                    pos.X += pxFontHeight;
                    Adr++;
                    cnt++;
                }
            }

            // カーソル表示
            if (cursor.Index == Data.Length)
            {
                if (rowDataCount == 0) rowDataCount = 1;

                int cursorX = cursor.Index % rowDataCount;
                int cursorY = cursor.Index / rowDataCount;
                if (cursorX == 0)
                {
                    pos.X = 0;
                    pos.Y = (cursorY + 1) * pxFontHeight;
                    DrawAddress(ref pos, Adr);
                }
                if (Focused)
                {
                    graph.BackColor = Color.Yellow;
                }
                else
                {
                    graph.BackColor = Color.DimGray;
                }
                pos.X = pxFontHeight * 5 + cursorX * pxFontHeight * 3 - 2;
                int width = pxFontHeight * 2 + 4;

                pos.Y = pxFontHeight + cursorY * pxFontHeight;
                int height = pxFontHeight;
                if (cursor.isInsMode)
                {
                    pos.Y += pxFontHeight - 2;
                    height = 3;
                }
                graph.FillRectangle(pos.X, pos.Y, width, height);
            }
        }

        private void DrawAddress(ref Point pos, int Adr)
        {
            Color fg = Color.WhiteSmoke;
            Color bg = Color.Black;
            if (!Focused)
            {
                fg = Color.Black;
                bg = Color.DimGray;
            }

            graph.DrawString($"{Adr:X4}:", ref pos, fg, bg);
        }

        private void DrawHeader()
        {
            Point pos = new(0, 0);
            Color fg = Color.LightGoldenrodYellow;
            Color bg = Color.DarkBlue;
            graph.DrawString("(H) :", ref pos, fg, bg);
            pos.X = pxFontHeight * 5;
            pos.Y = 0;
            int i;
            for (i = 0; i < 16; i++)
            {
                if (pos.X + pxFontHeight * 2 > Width) break;
                graph.DrawString($"+{i:X1} ", ref pos, fg, bg);
            }
            rowDataCount = i;
            graph.DrawLine(0, pxFontHeight - 1, Width, pxFontHeight - 1, fg);
        }


        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus();

            base.OnMouseDown(e);

            mouseSelecting = true;

            int index =                GetIndexFromPoint(                    e.Location);

            if(cursor.Editting)
            {
                if (cursor.isInsMode)
                {
                    Data = (byte[])cursor.InsertOldData!.Clone();
                    cursor.Index = cursor.InsertStartIndex;
                }
                else
                {
                    Data[cursor.Index] = cursor.OldValue;
                }

                cursor.Editting = false;
            }

            cursor.Index = index;
            cursor.SelectStart = index;
            cursor.SelectEnd = index;

            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (!mouseSelecting)
                return;

            int index =
                GetIndexFromPoint(
                    e.Location);

            cursor.Index = index;
            cursor.SelectEnd = index;

            Invalidate();
        }

        protected override void OnMouseUp(    MouseEventArgs e)
        {
            base.OnMouseUp(e);

            mouseSelecting = false;

            if (cursor.SelectStart
                == cursor.SelectEnd)
            {
                cursor.ClearSelection();
            }

            Invalidate();
        }

        private int GetIndexFromPoint(Point p)
        {
            // ヘッダ除外
            if (p.Y < pxFontHeight)
                return 0;

            int row =
                (p.Y - pxFontHeight)
                / pxFontHeight;

            int x =
                p.X - pxFontHeight * 5;

            if (x < 0)
                return Math.Min(
                    row * rowDataCount,
                    Data.Length);

            int column =
                x / (pxFontHeight * 3);

            if (column < 0)
                column = 0;

            if (column > rowDataCount)
                column = rowDataCount;

            int index =
                row * rowDataCount
                + column;

            return Math.Min(
                index,
                Data.Length);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

    }
}