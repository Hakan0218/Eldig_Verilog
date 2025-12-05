module Hemodynamic_Controller (
    input wire clk,         // Clock Signal
    input wire rst,         // Reset Signal (Active High)
    

    input wire A,           // S1: Cardiac Output Low
    input wire B1,          // S2: IBP Low (Hipotensi)
    input wire B2,          // S2: IBP High (Hipertensi)
    input wire C,           // S3: CVP High
    input wire E,           // S5: Renal Failure
    input wire D,           // S4: ScvO2 Low (Hipoksia) - Independen
     
    // --- OUTPUT AKTUATOR (6 Aktuator) ---
    output reg Y1,          // Fluid Pump
    output reg Y2,          // Vasopressor Pump
    output reg Y3,          // Inotrope Pump
    output reg Y4,          // Vasodilator Pump
    output reg Y5,          // CRRT Machine
    output reg Y6           // Oxygen Valve (Parallel)
);

    // --- 1. STATE ENCODING (3-bit Flip-Flop) ---
    localparam [2:0]
        S0_STABLE      = 3'b000,
        S1_HYPOVOLEMIC = 3'b001,
        S2_CARDIOGENIC = 3'b010,
        S3_VASOSHOCK   = 3'b011,
        S4_HYPERTENSION= 3'b100,
        S5_RENAL       = 3'b101,
        S6_ERROR       = 3'b110;

    reg [2:0] current_state, next_state;

    // --- 2. SEQUENTIAL LOGIC (D Flip-Flop Memori) ---
    always @(posedge clk or posedge rst) begin
        if (rst)
            current_state <= S0_STABLE;
        else
            current_state <= next_state;
    end

    // --- 3. COMBINATIONAL LOGIC (Next State Logic) ---
    always @(*) begin
        // Default: State tidak berubah (Latch)
        next_state = current_state; 

        // PRIORITAS TERTINGGI: Cek Error Sensor (Fail-Safe)
        if (B1 && B2) begin
            next_state = S6_ERROR;
        end
        else begin
            case (current_state)
                S0_STABLE: begin
                    if (A && B1) next_state = S1_HYPOVOLEMIC;
                    else if (B1 && !A) next_state = S3_VASOSHOCK;
                    else if (A || C) next_state = S2_CARDIOGENIC;
                    else if (B2) next_state = S4_HYPERTENSION;
                    else if (E) next_state = S5_RENAL;
                end

                S1_HYPOVOLEMIC: begin
                    if (C) next_state = S2_CARDIOGENIC; // Pindah jika overload
                    else if (!A && !B1) next_state = S0_STABLE; // Sembuh
                end

                S2_CARDIOGENIC: begin
                    if (B2) next_state = S4_HYPERTENSION; // Komplikasi
                    else if (!A && !C) next_state = S0_STABLE;
                end

                S3_VASOSHOCK: begin
                    if (!B1) next_state = S0_STABLE;
                end

                S4_HYPERTENSION: begin
                    if (!B2) next_state = S0_STABLE;
                end

                S5_RENAL: begin
                    if (!E) next_state = S0_STABLE;
                end
                
                S6_ERROR: begin
                    // Sistem terkunci sampai di-reset manual
                    next_state = S6_ERROR;
                end
            endcase
        end
    end

    // --- 4. OUTPUT LOGIC (Aktuator Logic) ---
    always @(*) begin
        // Reset output default
        Y1 = 0; Y2 = 0; Y3 = 0; Y4 = 0; Y5 = 0;

        case (current_state)
            S1_HYPOVOLEMIC: Y1 = 1;
            S2_CARDIOGENIC: Y3 = 1;
            S3_VASOSHOCK:   Y2 = 1;
            S4_HYPERTENSION:Y4 = 1;
            S5_RENAL:       Y5 = 1;
            S6_ERROR:       begin /* Semua OFF */ end 
        endcase
    end

    // --- 5. PARALLEL LOGIC (Oksigen Independen) ---
    // Logika ini berjalan di luar State Machine utama
    always @(*) begin
        if (D == 1'b1) 
            Y6 = 1; // Buka Oksigen jika Hipoksia
        else 
            Y6 = 0;
    end

endmodule