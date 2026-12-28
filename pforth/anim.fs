\ include ./anim.fs
\ : DOT 226 EMIT 150 EMIT 136 EMIT ;
: FULL  150 136 U8 ;   \ █
: TOP   150 128 U8 ;   \ ▀
: BOT   150 132 U8 ;   \ ▄
: SH1   150 145 U8 ;   \ ░
: SH2   150 146 U8 ;   \ ▒
: SH3   150 147 U8 ;   \ ▓
: HLINE 148 128 U8 ;   \ ─
: VLINE 148 130 U8 ;   \ │


\ --- Базовый вывод 3-байтовых UTF-8 символов ---
: U8    ( b2 b3 -- )  226 EMIT SWAP EMIT EMIT ;
: BLK   ( -- )        150 136 U8 ;   \ █
: S1    ( -- )        150 145 U8 ;   \ ░ (25%)
: S2    ( -- )        150 146 U8 ;   \ ▒ (50%)
: S3    ( -- )        150 147 U8 ;   \ ▓ (75%)

\ --- Квадратные пиксели (2 символа в ширину) ---
: C0    ( -- )        2 SPACES ;     \ 0: пусто
: C1    ( -- )        S1 S1 ;        \ 1: ░░
: C2    ( -- )        S2 S2 ;        \ 2: ▒▒
: C3    ( -- )        S3 S3 ;        \ 3: ▓▓
: C4    ( -- )        BLK BLK ;      \ 4: ██


: BLK  226 EMIT 150 EMIT 136 EMIT ;
: BLK1  226 EMIT 150 EMIT 136 EMIT ;
: DOT  BLK BLK ;
: GAP  2 SPACES ;
: R1 DOT DOT DOT DOT DOT CR ;
: R2 DOT GAP GAP GAP DOT CR ;
: R3 DOT GAP DOT GAP DOT CR ;

\ cr  R3  R3 R1 R3
\ cr  R3  R3 R2 R2 R1 R3
\ cr  R3  R3 R2 R1 R3 
