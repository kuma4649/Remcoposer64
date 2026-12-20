using Remcoposer64.Common;
using Remcoposer64.Common.Render;
using System.ComponentModel;

namespace Remcoposer64.SysExEditorPanel
{
    public class pnlPattern : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int LCDType { get; set; } = 0;

        protected IGraph graph;
        protected int pxFontHeight { get; private set; }
        public Setting Setting { get; private set; } = null;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Edit { get; set; } = false;

        private CursorInfo cursor;

        protected bool IsReady =>
            graph != null
            && Setting != null;
        public pnlPattern()
        {
            SetStyle(
                ControlStyles.Selectable,
                true);

            TabStop = true;
        }
        private int[][] data;

        private bool drawing;
        private int drawValue;
        private Point lastDot = new(-1, -1);
        private Point oldDot = new(-1, -1);

        public virtual void SetContext(Setting setting, CursorInfo cursor)
        {
            Setting = setting;
            this.cursor = cursor;
            this.pxFontHeight = Setting.common.FontSize;

            data = new int[64][];
            for (int i = 0; i < 64; i++)
            {
                data[i] = new int[160];
            }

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

            graph?.LoadImage(0, "Resource\\rLCDGS01.png", new Dictionary<int, Rectangle>()
                {
                    { 0, new Rectangle( 0, 0, 10, 5) }, // Dot Off
                    { 1, new Rectangle( 9, 0, 10, 5) }, // Dot On
                });
            graph?.LoadImage(1, "Resource\\rLCDGS02.png", new Dictionary<int, Rectangle>()
                {
                    { 0, new Rectangle(  0, 0, 20, 10) }, // Dot Off
                    { 1, new Rectangle( 18, 0, 20, 10) }, // Dot On
                });
            graph?.LoadImage(2, "Resource\\rLCDGS03.png", new Dictionary<int, Rectangle>()
                {
                    { 0, new Rectangle(  0, 0, 30, 15) }, // Dot Off
                    { 1, new Rectangle( 27, 0, 30, 15) }, // Dot On
                });

            graph?.LoadImage(3, "Resource\\rLCDXG01.png", new Dictionary<int, Rectangle>()
                {
                    { 0, new Rectangle( 0, 0, 10, 5) }, // Dot Off
                    { 1, new Rectangle( 9, 0, 10, 5) }, // Dot On
                });
            graph?.LoadImage(4, "Resource\\rLCDXG02.png", new Dictionary<int, Rectangle>()
                {
                    { 0, new Rectangle(  0, 0, 20, 10) }, // Dot Off
                    { 1, new Rectangle( 18, 0, 20, 10) }, // Dot On
                });
            graph?.LoadImage(5, "Resource\\rLCDXG03.png", new Dictionary<int, Rectangle>()
                {
                    { 0, new Rectangle(  0, 0, 30, 15) }, // Dot Off
                    { 1, new Rectangle( 27, 0, 30, 15) }, // Dot On
                });

            graph?.LoadImage(6, "Resource\\rLCD8501.png", new Dictionary<int, Rectangle>()
                {
                    { 0, new Rectangle( 0, 0, 1, 1) }, // Dot Off
                    { 1, new Rectangle( 1, 0, 1, 1) }, // Dot On
                });
            graph?.LoadImage(7, "Resource\\rLCD8502.png", new Dictionary<int, Rectangle>()
                {
                    { 0, new Rectangle(  0, 0, 2, 2) }, // Dot Off
                    { 1, new Rectangle(  2, 0, 2, 2) }, // Dot On
                });
            graph?.LoadImage(8, "Resource\\rLCD8503.png", new Dictionary<int, Rectangle>()
                {
                    { 0, new Rectangle(  0, 0, 3, 3) }, // Dot Off
                    { 1, new Rectangle(  3, 0, 3, 3) }, // Dot On
                });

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

            // 液晶画面描画( LCDType= 0:GS, 1:8850, 2:XG )
            int ptnSize = pxFontHeight == 16 ? 2 : (pxFontHeight == 12 ? 1 : 0);
            int imageId;
            int ptnWidth;
            int ptnHeight;
            int resWidth;
            int resHeight;
            if (LCDType != 1)
            {
                imageId = LCDType == 0 ? ptnSize : (ptnSize + 3);
                ptnWidth = pxFontHeight == 16 ? 27 : (pxFontHeight == 12 ? 18 : 9);
                ptnHeight = pxFontHeight == 16 ? 12 : (pxFontHeight == 12 ? 8 : 4);
                resWidth = 16;
                resHeight = 16;
            }
            else
            {
                imageId = ptnSize + 6;
                ptnWidth = pxFontHeight == 16 ? 3 : (pxFontHeight == 12 ? 2 : 1);
                ptnHeight = pxFontHeight == 16 ? 3 : (pxFontHeight == 12 ? 2 : 1);
                resWidth = 160;
                resHeight = 64;
            }

            for (int x = 0; x < resWidth; x++)
            {
                for (int y = 0; y < resHeight; y++)
                {
                    graph.DrawImage(imageId, data[y][x], x * ptnWidth, y * ptnHeight);
                }
            }

            // Cursor描画

            int cx = cursor.lcdDot.X * ptnWidth;
            int cy = cursor.lcdDot.Y * ptnHeight;

            graph.BackColor = Color.White;
            int thin = pxFontHeight == 16 ? 3 : (pxFontHeight == 12 ? 2 : 1);
            if (LCDType != 1)
            {
                ptnWidth = pxFontHeight == 16 ? 30 : (pxFontHeight == 12 ? 20 : 10);
                ptnHeight = pxFontHeight == 16 ? 15 : (pxFontHeight == 12 ? 10 : 5);
            }
            else
            {
                ptnWidth = pxFontHeight == 16 ? 3 : (pxFontHeight == 12 ? 2 : 1);
                ptnHeight = pxFontHeight == 16 ? 3 : (pxFontHeight == 12 ? 2 : 1);
            }

            graph.FillRectangle(cx, cy, ptnWidth, thin);
            graph.FillRectangle(cx, cy, thin, ptnHeight);
            graph.FillRectangle(cx + ptnWidth - thin, cy, thin, ptnHeight);
            graph.FillRectangle(cx, cy + ptnHeight - thin, ptnWidth, thin);
        }


        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus();

            base.OnMouseDown(e);

            if (!UpdateCursor(e))
                return;
            
            Edit = true;

            if (e.Button == MouseButtons.Left)
            {
                drawing = true;
                drawValue = 1;
            }
            else if (e.Button == MouseButtons.Right)
            {
                drawing = true;
                drawValue = 0;
            }

            if (drawing)
            {
                data[cursor.lcdDot.Y][cursor.lcdDot.X]
                    = drawValue;

                lastDot = cursor.lcdDot;
            }

            if (oldDot != cursor.lcdDot)
            {
                Invalidate();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (!UpdateCursor(e))
                return;

            if (drawing)
            {
                Plot(drawValue);
            }

            if (oldDot != cursor.lcdDot)
            {
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            drawing = false;
            lastDot = new Point(-1, -1);

            if (oldDot != cursor.lcdDot)
            {
                Invalidate();
            }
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



        private void GetPatternInfo(
            out int ptnWidth,
            out int ptnHeight,
            out int resWidth,
            out int resHeight)
        {
            if (LCDType != 1)
            {
                ptnWidth =
                    pxFontHeight == 16 ? 27 :
                    pxFontHeight == 12 ? 18 : 9;

                ptnHeight =
                    pxFontHeight == 16 ? 12 :
                    pxFontHeight == 12 ? 8 : 4;

                resWidth = 16;
                resHeight = 16;
            }
            else
            {
                ptnWidth =
                    pxFontHeight == 16 ? 3 :
                    pxFontHeight == 12 ? 2 : 1;

                ptnHeight =
                    pxFontHeight == 16 ? 3 :
                    pxFontHeight == 12 ? 2 : 1;

                resWidth = 160;
                resHeight = 64;
            }
        }

        private bool UpdateCursor(MouseEventArgs e)
        {
            GetPatternInfo(
                out int ptnWidth,
                out int ptnHeight,
                out int resWidth,
                out int resHeight);

            int x = e.X / ptnWidth;
            int y = e.Y / ptnHeight;

            if (x < 0 || y < 0
                || x >= resWidth
                || y >= resHeight)
            {
                return false;
            }

            oldDot = cursor.lcdDot;

            cursor.lcdDot = new Point(x, y);

            //cursor.lcd = new Point(
            //    x * ptnWidth,
            //    y * ptnHeight);

            return true;
        }
        
        private void Plot(int value)
        {
            DrawLine(
                lastDot.X,
                lastDot.Y,
                cursor.lcdDot.X,
                cursor.lcdDot.Y,
                value);

            lastDot = cursor.lcdDot;
        }

        private void DrawLine(
    int x0,
    int y0,
    int x1,
    int y1,
    int value)
        {
            int dx = Math.Abs(x1 - x0);
            int sx = x0 < x1 ? 1 : -1;

            int dy = -Math.Abs(y1 - y0);
            int sy = y0 < y1 ? 1 : -1;

            int err = dx + dy;

            while (true)
            {
                if (y0 >= 0 && y0 < data.Length
                    && x0 >= 0 && x0 < data[y0].Length)
                {
                    data[y0][x0] = value;
                }

                if (x0 == x1 && y0 == y1)
                    break;

                int e2 = err * 2;

                if (e2 >= dy)
                {
                    err += dy;
                    x0 += sx;
                }

                if (e2 <= dx)
                {
                    err += dx;
                    y0 += sy;
                }
            }
        }

        private void LoadGS(byte[] buf)
        {
            for (int y = 0; y < 64; y++)
            {
                Array.Clear(data[y], 0, data[y].Length);
            }

            for (int n = 0; n < 64; n++)
            {
                int block = n / 16;
                int y = n % 16;

                byte s = buf[n];

                if (block < 3)
                {
                    int x = block * 5;

                    data[y][x + 0] = (s & 0x10) != 0 ? 1 : 0;
                    data[y][x + 1] = (s & 0x08) != 0 ? 1 : 0;
                    data[y][x + 2] = (s & 0x04) != 0 ? 1 : 0;
                    data[y][x + 3] = (s & 0x02) != 0 ? 1 : 0;
                    data[y][x + 4] = (s & 0x01) != 0 ? 1 : 0;
                }
                else
                {
                    data[y][15] = (s & 0x10) != 0 ? 1 : 0;
                }
            }
        }

        public byte[] SaveGS()
        {
            byte[] buf = new byte[64];

            for (int n = 0; n < 64; n++)
            {
                int block = n / 16;
                int y = n % 16;

                byte s = 0;

                if (block < 3)
                {
                    int x = block * 5;

                    if (data[y][x + 0] != 0) s |= 0x10;
                    if (data[y][x + 1] != 0) s |= 0x08;
                    if (data[y][x + 2] != 0) s |= 0x04;
                    if (data[y][x + 3] != 0) s |= 0x02;
                    if (data[y][x + 4] != 0) s |= 0x01;
                }
                else
                {
                    if (data[y][15] != 0)
                        s |= 0x10;
                }

                buf[n] = s;
            }

            return buf;
        }

        private void LoadXG(byte[] buf)
        {
            if (buf == null || buf.Length < 48)
                return;

            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    data[y][x] = 0;
                }
            }

            for (int n = 0; n < 48; n++)
            {
                int block = n / 16;
                int y = n % 16;

                byte s = buf[n];

                switch (block)
                {
                    case 0:
                        data[y][0] = (s & 0x40) != 0 ? 1 : 0;
                        data[y][1] = (s & 0x20) != 0 ? 1 : 0;
                        data[y][2] = (s & 0x10) != 0 ? 1 : 0;
                        data[y][3] = (s & 0x08) != 0 ? 1 : 0;
                        data[y][4] = (s & 0x04) != 0 ? 1 : 0;
                        data[y][5] = (s & 0x02) != 0 ? 1 : 0;
                        data[y][6] = (s & 0x01) != 0 ? 1 : 0;
                        break;

                    case 1:
                        data[y][7] = (s & 0x40) != 0 ? 1 : 0;
                        data[y][8] = (s & 0x20) != 0 ? 1 : 0;
                        data[y][9] = (s & 0x10) != 0 ? 1 : 0;
                        data[y][10] = (s & 0x08) != 0 ? 1 : 0;
                        data[y][11] = (s & 0x04) != 0 ? 1 : 0;
                        data[y][12] = (s & 0x02) != 0 ? 1 : 0;
                        data[y][13] = (s & 0x01) != 0 ? 1 : 0;
                        break;

                    case 2:
                        data[y][14] = (s & 0x40) != 0 ? 1 : 0;
                        data[y][15] = (s & 0x20) != 0 ? 1 : 0;
                        break;
                }
            }
        }

        public byte[] SaveXG()
        {
            byte[] buf = new byte[48];

            for (int n = 0; n < 48; n++)
            {
                int block = n / 16;
                int y = n % 16;

                byte s = 0;

                switch (block)
                {
                    case 0:
                        if (data[y][0] != 0) s |= 0x40;
                        if (data[y][1] != 0) s |= 0x20;
                        if (data[y][2] != 0) s |= 0x10;
                        if (data[y][3] != 0) s |= 0x08;
                        if (data[y][4] != 0) s |= 0x04;
                        if (data[y][5] != 0) s |= 0x02;
                        if (data[y][6] != 0) s |= 0x01;
                        break;

                    case 1:
                        if (data[y][7] != 0) s |= 0x40;
                        if (data[y][8] != 0) s |= 0x20;
                        if (data[y][9] != 0) s |= 0x10;
                        if (data[y][10] != 0) s |= 0x08;
                        if (data[y][11] != 0) s |= 0x04;
                        if (data[y][12] != 0) s |= 0x02;
                        if (data[y][13] != 0) s |= 0x01;
                        break;

                    case 2:
                        if (data[y][14] != 0) s |= 0x40;
                        if (data[y][15] != 0) s |= 0x20;
                        break;
                }

                buf[n] = s;
            }

            return buf;
        }

        private void Load8850(byte[] buf)
        {
            if (buf == null || buf.Length < 1728)
                return;

            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 160; x++)
                {
                    data[y][x] = 0;
                }
            }

            for (int y = 0; y < 64; y++)
            {
                for (int n = 0; n < 27; n++)
                {
                    byte s = buf[y * 27 + n];

                    int xBase = n * 6;

                    for (int d = 0; d < 6; d++)
                    {
                        int x = xBase + d;

                        if (x >= 160)
                            break;

                        data[y][x]
                            = ((s & (0x20 >> d)) != 0)
                            ? 1
                            : 0;
                    }
                }
            }
        }

        private byte[] Save8850()
        {
            byte[] buf = new byte[1728];

            for (int y = 0; y < 64; y++)
            {
                for (int n = 0; n < 27; n++)
                {
                    byte s = 0;

                    int xBase = n * 6;

                    for (int d = 0; d < 6; d++)
                    {
                        int x = xBase + d;

                        if (x >= 160)
                            break;

                        if (data[y][x] != 0)
                        {
                            s |= (byte)(0x20 >> d);
                        }
                    }

                    buf[y * 27 + n] = s;
                }
            }

            return buf;
        }

        public void Load(byte[] sysEx)
        {
            Edit = false;

            for (int i = 0; i < data.Length; i++)
            {
                for(int j = 0; j < data[i].Length; j++)
                {
                    data[i][j] = 0;
                }
            }

            if (sysEx == null) return;
            if (sysEx.Length < 8) return;

            // SysExからGS、8850、XGを判定する
            int sysExType = 0;

            if (sysEx[0] != 0xf0) return;
            if (sysEx[1] != 0x41 && sysEx[1] != 0x43) return;

            byte manufactureID = sysEx[1];
            int adr = 0;
            int ptr = 0;
            if (manufactureID == 0x43)//YAMAHA ID?
            {
                if ((sysEx[2] & 0xf0) != 0x10) return;
                if (sysEx[3] != 0x4c) return;
                adr = sysEx[4] * 0x10000 + sysEx[5] * 0x100 + sysEx[6];
                ptr = 7;
            }
            else if (manufactureID == 0x41)//Roland ID
            {
                ptr = 5;
                if (sysEx[ptr] == 0x83) ptr++;
                adr = sysEx[ptr] * 0x10000 + sysEx[ptr+1] * 0x100 + sysEx[ptr+2];
                ptr += 3;
            }


            // GSのSysEx0x41か XGのSysEx0x43か 
            sysExType = -1;
            if (manufactureID == 0x41)
            {
                // 10Page分調査
                for(int i = 0; i < 10; i++)
                {
                    if (adr >= (0x10_00_00 + (i / 2 + 1) * 0x100 + ((i % 2) == 0 ? 0x00 : 0x40))
                        && adr <= (0x10_00_00 + (i / 2 + 1) * 0x100 + ((i % 2) == 0 ? 0x3f : 0x7f)))
                    {
                        //GS DISPLAY Dot Data
                        sysExType = 0;
                        break;
                    }
                }
                if (adr >= 0x200000 && adr < 0x201000)
                {
                    //8850Display Dot Data(160px x 64 px) ((27byte x 4row) x 16set)
                    sysExType = 1;
                }
            }
            else if (manufactureID == 0x43)
            {
                if (adr >= 0x070000 && adr <= 0x07002f)
                {
                    //XG DISPLAY Dot Data
                    sysExType = 2;
                }

            }
            if (sysExType == -1) return;

            if (sysExType == 0)// GS
            {
                if (sysEx.Length < ptr + 64) return;
                byte[] lcd = new byte[64];
                Array.Copy(sysEx, ptr, lcd, 0, 64);
                LoadGS(lcd);
            }
            else if (sysExType == 1)// 8850
            {
                if (sysEx.Length < ptr + 1728) return;
                byte[] lcd = new byte[1728];
                Array.Copy(sysEx, ptr, lcd, 0, lcd.Length);
                Load8850(lcd);
            }
            else if (sysExType == 2)// XG
            {
                if (sysEx.Length < ptr + 48) return;
                byte[] lcd = new byte[48];
                Array.Copy(sysEx, ptr, lcd, 0, 48);
                LoadXG(lcd);
            }

            Invalidate();
        }


    }
}