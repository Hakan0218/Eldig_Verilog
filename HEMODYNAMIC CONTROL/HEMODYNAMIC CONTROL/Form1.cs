using System;
using System.Drawing;
using System.Windows.Forms;

namespace HEMODYNAMIC_CONTROL
{
    // Definisi State Logika
    public enum SystemState
    {
        S0_STABLE, S1_HYPOVOLEMIC, S2_CARDIOGENIC, S3_VASOSHOCK,
        S4_HYPERTENSION, S5_RENAL, S6_ERROR
    }

    public partial class Form1 : Form
    {
        // --- 1. DEKLARASI VARIABEL ---
        private SystemState currentState = SystemState.S0_STABLE;

        // Komponen Tampilan
        private CheckBox chkA, chkB1, chkB2, chkC, chkE, chkD;
        private Panel pnlY1, pnlY2, pnlY3, pnlY4, pnlY5, pnlY6;
        private Label lblState;
        private Timer logicTimer;

        public Form1()
        {
            // InitializeComponent();  <-- DIHAPUS/DIKOMENTAR KARENA MENGGUNAKAN UI MANUAL

            // --- 2. SETTING JENDELA APLIKASI ---
            this.Text = "Hemodynamic Simulation";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- 3. PANGGIL FUNGSI PEMBUAT TOMBOL ---
            BuatTampilanOtomatis();

            // --- 4. NYALAKAN TIMER (Jantung Logika) ---
            logicTimer = new Timer();
            logicTimer.Interval = 100; // Cek setiap 100 ms
            logicTimer.Tick += LogicTimer_Tick;
            logicTimer.Start();
        }

        // --- FUNGSI KHUSUS UNTUK MENGGAMBAR TOMBOL ---
        private void BuatTampilanOtomatis()
        {
            // Buat Judul
            Label judulIn = new Label() { Text = "INPUT SENSOR", Location = new Point(20, 20), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };
            this.Controls.Add(judulIn);

            // Buat 6 Checkbox (Sensor)
            chkA = BikinCheckBox("A (Low CO)", 30, 50);
            chkB1 = BikinCheckBox("B1 (Low BP / Hipotensi)", 30, 80);
            chkB2 = BikinCheckBox("B2 (High BP / Hipertensi)", 30, 110);
            chkC = BikinCheckBox("C (High CVP)", 30, 140);
            chkE = BikinCheckBox("E (Renal Fail)", 30, 170);
            chkD = BikinCheckBox("D (Hipoksia) - Oksigen", 30, 200);
            chkD.ForeColor = Color.Blue;

            // Buat Judul Output
            Label judulOut = new Label() { Text = "STATUS AKTUATOR", Location = new Point(300, 20), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };
            this.Controls.Add(judulOut);

            // Buat 6 Panel (Lampu)
            pnlY1 = BikinLampu(300, 50, "Y1: Fluid Pump");
            pnlY2 = BikinLampu(300, 90, "Y2: Vasopressor");
            pnlY3 = BikinLampu(300, 130, "Y3: Inotrope");
            pnlY4 = BikinLampu(300, 170, "Y4: Vasodilator");
            pnlY5 = BikinLampu(300, 210, "Y5: CRRT");
            pnlY6 = BikinLampu(300, 250, "Y6: Oxygen Valve");

            // Buat Label Status Besar
            lblState = new Label();
            lblState.Location = new Point(20, 300);
            lblState.AutoSize = true;
            lblState.Font = new Font("Arial", 16, FontStyle.Bold);
            lblState.Text = "State: S0_STABLE";
            this.Controls.Add(lblState);
        }

        // --- LOGIKA UTAMA ---
        private void LogicTimer_Tick(object sender, EventArgs e)
        {
            // A. BACA STATUS SENSOR
            bool A = chkA.Checked;
            bool B1 = chkB1.Checked;
            bool B2 = chkB2.Checked;
            bool C = chkC.Checked;
            bool E = chkE.Checked;
            bool D = chkD.Checked;

            SystemState nextState = currentState;

            // B. PROSES FSM (PINDAH STATE)
            if (B1 && B2) // Error Check
            {
                nextState = SystemState.S6_ERROR;
            }
            else
            {
                switch (currentState)
                {
                    case SystemState.S0_STABLE:
                        if (A && B1) nextState = SystemState.S1_HYPOVOLEMIC;
                        else if (B1 && !A) nextState = SystemState.S3_VASOSHOCK;
                        else if (A || C) nextState = SystemState.S2_CARDIOGENIC;
                        else if (B2) nextState = SystemState.S4_HYPERTENSION;
                        else if (E) nextState = SystemState.S5_RENAL;
                        break;

                    case SystemState.S1_HYPOVOLEMIC:
                        if (C) nextState = SystemState.S2_CARDIOGENIC;
                        else if (!A && !B1) nextState = SystemState.S0_STABLE;
                        break;

                    case SystemState.S2_CARDIOGENIC:
                        if (B2) nextState = SystemState.S4_HYPERTENSION;
                        else if (!A && !C) nextState = SystemState.S0_STABLE;
                        break;

                    case SystemState.S3_VASOSHOCK:
                        if (!B1) nextState = SystemState.S0_STABLE;
                        break;

                    case SystemState.S4_HYPERTENSION:
                        if (!B2) nextState = SystemState.S0_STABLE;
                        break;

                    case SystemState.S5_RENAL:
                        if (!E) nextState = SystemState.S0_STABLE;
                        break;

                    case SystemState.S6_ERROR:
                        if (!B1 || !B2) nextState = SystemState.S0_STABLE;
                        break;
                }
            }

            currentState = nextState;
            lblState.Text = "Current State: " + currentState.ToString();

            // Ubah Warna Tulisan Status
            if (currentState == SystemState.S0_STABLE) lblState.ForeColor = Color.Green;
            else if (currentState == SystemState.S6_ERROR) lblState.ForeColor = Color.Red;
            else lblState.ForeColor = Color.OrangeRed;

            // C. TENTUKAN LAMPU MANA YANG NYALA (LOGIKA OUTPUT)
            bool Y1 = false, Y2 = false, Y3 = false, Y4 = false, Y5 = false, Y6 = false;

            switch (currentState)
            {
                case SystemState.S1_HYPOVOLEMIC: Y1 = true; break;
                case SystemState.S2_CARDIOGENIC: Y3 = true; break;
                case SystemState.S3_VASOSHOCK: Y2 = true; break;
                case SystemState.S4_HYPERTENSION: Y4 = true; break;
                case SystemState.S5_RENAL: Y5 = true; break;
                case SystemState.S6_ERROR: /* Semua Mati */ break;
            }

            // Logika Oksigen (Paralel)
            if (D) Y6 = true;

            // D. UPDATE WARNA LAMPU DI LAYAR
            UbahWarnaLampu(pnlY1, Y1);
            UbahWarnaLampu(pnlY2, Y2);
            UbahWarnaLampu(pnlY3, Y3);
            UbahWarnaLampu(pnlY4, Y4);
            UbahWarnaLampu(pnlY5, Y5);
            UbahWarnaLampu(pnlY6, Y6);
        }

        // --- FUNGSI BANTUAN ---
        private CheckBox BikinCheckBox(string text, int x, int y)
        {
            CheckBox cb = new CheckBox();
            cb.Text = text;
            cb.Location = new Point(x, y);
            cb.AutoSize = true;
            this.Controls.Add(cb);
            return cb;
        }

        private Panel BikinLampu(int x, int y, string labelText)
        {
            Panel p = new Panel();
            p.Size = new Size(40, 20);
            p.Location = new Point(x, y);
            p.BackColor = Color.Gray;
            p.BorderStyle = BorderStyle.Fixed3D;
            this.Controls.Add(p);

            Label l = new Label();
            l.Text = labelText;
            l.Location = new Point(x + 50, y);
            l.AutoSize = true;
            this.Controls.Add(l);
            return p;
        }

        private void UbahWarnaLampu(Panel p, bool nyala)
        {
            if (nyala) p.BackColor = Color.Lime; // Hijau Terang
            else p.BackColor = Color.Gray;       // Abu-abu Gelap
        }
    }
}