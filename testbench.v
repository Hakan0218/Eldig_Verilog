// --- TESTBENCH CODE ---
module tb_hemodynamic;

    // Inputs (Reg karena kita yang ubah nilainya)
    reg clk;
    reg rst;
    reg A, B1, B2, C, E, D;

    // Outputs (Wire karena hasil dari modul)
    wire Y1, Y2, Y3, Y4, Y5, Y6;

    // Panggil Modul Utama
    Hemodynamic_Controller uut (
        .clk(clk), .rst(rst),
        .A(A), .B1(B1), .B2(B2), .C(C), .E(E), .D(D),
        .Y1(Y1), .Y2(Y2), .Y3(Y3), .Y4(Y4), .Y5(Y5), .Y6(Y6)
    );

    // 1. Buat Clock (Setiap 5 detik toggle -> Periode 10)
    always #5 clk = ~clk;

    // 2. Skenario Pengujian
    initial begin
        // --- Setup Awal ---
        $dumpfile("dump.vcd"); $dumpvars; // Wajib untuk EDA Playground
        clk = 0; rst = 1;
        A=0; B1=0; B2=0; C=0; E=0; D=0;
        
        // Reset Sistem
        #10 rst = 0;
        $display("Time: %0t | Status: START", $time);

        // --- KASUS 1: NORMAL ---
        #20; // Tunggu 20ns
        // Semua input 0, harusnya Output 0 semua

        // --- KASUS 2: HIPOVOLEMIA (A=1, B1=1) ---
        #20 A=1; B1=1;
        // Harusnya Y1 (Fluid) ON

        // --- KASUS 3: SEMBUH ---
        #20 A=0; B1=0;

        // --- KASUS 4: HIPERTENSI (B2=1) ---
        #20 B2=1;
        // Harusnya Y4 (Vasodilator) ON

        // --- KASUS 5: HIPOKSIA (Oksigen Independen D=1) ---
        // Kita tes nyalakan Oksigen saat Hipertensi
        #20 D=1;
        // Harusnya Y4 tetap ON, dan Y6 (Oksigen) jadi ON

        // --- KASUS 6: SYSTEM ERROR (B1=1 & B2=1) ---
        #20 B2=1; B1=1; D=0;
        // Harusnya Semua Output OFF (Kecuali Y6 jika D nyala, tapi disini D dimatikan)

        // --- SELESAI ---
        #50 $finish;
    end
    
    // Monitor Text Output (Opsional, agar muncul di log)
    initial begin
        $monitor("Time=%0t | Inputs(A,B1,B2,C,E)=%b%b%b%b%b | Oxy(D)=%b || Outputs(Y1-Y6)=%b %b %b %b %b %b", 
                 $time, A, B1, B2, C, E, D, Y1, Y2, Y3, Y4, Y5, Y6);
    end

endmodule