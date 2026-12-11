include grid.fs

create neighbors
	 $10 c, $21 c, $12 c, $01 c,

: neighbor-offset { ui uwidth -- di }
	ui chars neighbors + c@
	dup 4 rshift 1-
	swap $f and 1- uwidth * +
;

: neighbor-pos { ui ux uy -- ux uy }
	ui chars neighbors + c@
	dup 4 rshift 1- ux +
	swap $f and 1- uy +
;

: cell-outgoing ( cell -- weak-mask strong-mask )
	case
		0        of $0 $0 endof
		[char] # of $0 $0 endof
		[char] . of $f $0 endof
		[char] | of $0 $5 endof
		[char] - of $0 $a endof
		[char] F of $0 $6 endof
		[char] 7 of $0 $c endof
		[char] L of $0 $3 endof
		[char] J of $0 $9 endof
		." Bad character for cell-sides: " emit cr 0 /
	endcase
;

: is-hole ( cell -- fhole )
	cell-outgoing drop 0<>
;

: is-trace ( cell -- fhole )
	cell-outgoing nip 0<>
;

: trace-from-dirs ( dirs -- char fok )
	case
		$5 of [char] | true endof
		$a of [char] - true endof
		$6 of [char] F true endof
		$c of [char] 7 true endof
		$3 of [char] L true endof
		$9 of [char] J true endof
		drop 0 false dup
	endcase
;

: derive-trace { weak-mask strong-mask -- char fok }
	strong-mask trace-from-dirs ?dup if exit then
	drop
	weak-mask strong-mask or trace-from-dirs
;

: outgoing-to-incoming { weak-mask strong-mask outmask inmask -- weak-mask strong-mask }
	weak-mask outmask and 0<> inmask and
	strong-mask outmask and 0<> inmask and
;

: merge-incoming ( weak1 strong1 weak2 strong2 -- weak-mask strong-mask )
	rot or >r or r>
;

: cell-incoming { ux uy c-grid uwidth uheight -- weak-mask strong-mask }
	ux uy 1- c-grid uwidth uheight grid@ cell-outgoing 4 1 outgoing-to-incoming
	ux 1+ uy c-grid uwidth uheight grid@ cell-outgoing 8 2 outgoing-to-incoming merge-incoming
	ux uy 1+ c-grid uwidth uheight grid@ cell-outgoing 1 4 outgoing-to-incoming merge-incoming
	ux 1- uy c-grid uwidth uheight grid@ cell-outgoing 2 8 outgoing-to-incoming merge-incoming
;

: derive-grid { c-grid uwidth uheight -- }
	begin
		true
		uheight 0 do
			uwidth 0 do
				i j c-grid uwidth uheight grid@ [char] . = if
					i j c-grid uwidth uheight cell-incoming derive-trace if
						i j c-grid uwidth uheight grid!
						drop false
					else
						drop
					then
				then
			loop
		loop
	until
;

: position-factor ( ux uy -- factor )
	swap 1000 * + 1+
;

: cell-print-time ( cell -- time )
	case
		[char] # of 0 endof
		[char] . of 0 endof
		[char] | of 2 endof
		[char] - of 3 endof
		[char] F of 5 endof
		[char] 7 of 7 endof
		[char] L of 11 endof
		[char] J of 13 endof
		." Bad character for print-time: " emit cr 0 /
	endcase
;

: print-time { c-grid uwidth uheight -- upart1 }
	0
	uheight 0 do
		uwidth 0 do
			i j c-grid uwidth uheight grid@
			cell-print-time i j position-factor * +
		loop
	loop
;

: show-grid { c-grid uwidth uheight -- }
	uheight 0 do
		uwidth 0 do
			i j c-grid uwidth uheight grid@ emit
		loop
		cr
	loop
;

: run { c-path upath | c-grid uwidth uheight worked -- upart1 }
	c-path upath load-grid to uheight to uwidth to c-grid
	c-grid uwidth uheight derive-grid
	\ c-grid uwidth uheight show-grid
	c-grid uwidth uheight print-time
	c-grid free throw
;

." Example 1: " cr
s" 9_ex1.txt" run
." Part 1: " . cr
cr

." Example 2:" cr
s" 9_ex2.txt" run
." Part 1: " . cr
cr

." Example 3:" cr
s" 9_ex3.txt" run
." Part 1: " . cr
cr

." Problem:" cr
s" 9.txt" run
." Part 1: " . cr
cr

.s
