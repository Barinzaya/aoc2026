include file.fs
include string.fs

: has-neighbor ( light neighbor -- fhas )
	$0001000100010001 * xor
	$7fff7fff7fff7fff +
	$8000800080008000 tuck and <>
;

: num-neighbors ( light -- unum )
	0 swap
	begin
		?dup
	while
		swap 1+ swap
		16 rshift
	repeat
;

: add-neighbor ( light neighbor -- new-light )
	2dup has-neighbor if
		drop
	else
		swap 16 lshift or
	then
;

: begin-neighbors ( light -- neighbor -- ) ( R: -- remaining -- ) ( C: -- orig dest )
	postpone >r
	postpone begin
	postpone r>
	postpone ?dup
	postpone while
	postpone dup
	16 postpone literal postpone rshift
	postpone >r
	$7fff postpone literal postpone and
; IMMEDIATE

: common-neighbor { ignore a b | neighbor -- common-neighbor fok }
	a begin-neighbors
		to neighbor
		ignore neighbor <> if
			b neighbor has-neighbor if
				r> drop neighbor true exit
			then
		then
	repeat
	drop -1 false
;

: parse-rows { c-data udata | a-lights ulen ucap upos -- a-lights unum-lights }
	0 to ulen
	16 to ucap
	ucap cells allocate throw to a-lights
	a-lights ucap cells erase

	c-data udata
	begin
		?dup
	while
		$a split-at-first-char drop
		consume-number 0= throw to upos
		upos ulen u< 0= if
			upos ucap u< 0= if
				upos ucap
				begin
					2* 2dup u<
				until
				nip
				a-lights over cells resize throw to a-lights
				to ucap
			then

			upos 1+
			a-lights ulen cells +
			over ulen - cells erase
			to ulen
		then

		s" -" strip-prefix 0= throw

		0 >r
		begin
			?dup
		while
			consume-number 0= throw
			r> 16 lshift or >r
			s" ," strip-prefix drop
		repeat
		drop

		r> a-lights upos cells + !
	repeat
	drop

	ulen 1 do
		a-lights i cells + @
		begin
			?dup
		while
			dup $7fff and
			cells a-lights + dup @ i add-neighbor swap !
			16 rshift
		repeat
	loop

	a-lights ulen cells resize throw ulen
;

: count-used ( a-lights unum-lights -- unum-used )
	0 swap
	1 do
		over i cells + @ 0<> negate +
	loop
	nip
;

: find-corner ( a-lights unum-lights -- ucorner fok )
	1 do
		dup i cells + @ 1- $7fffffff u< if
			drop i true unloop exit
		then
	loop
	drop -1 false
;

: next-edge-or-corner { uignore uorigin a-lights | unext -- unext fok }
	uorigin cells a-lights + @ begin-neighbors
		to unext
		unext uignore <> if
			unext cells a-lights + @ $1000000000000 u< if
				r> drop unext true exit
			then
		then
	repeat
	-1 false
;

: fill-first-row { a-lights unum-lights a-row | uignore ucurr uwidth -- uwidth }
	a-lights unum-lights find-corner 0= if
		." No initial corner!" cr abort
	then
	to ucurr
	ucurr a-row !

	-1 to uignore
	1 to uwidth

	begin
		uignore ucurr a-lights next-edge-or-corner
		0= if
			." No next cell!" cr abort
		then
		ucurr to uignore to ucurr
		ucurr uwidth cells a-row + !
		uwidth 1+ to uwidth
		ucurr cells a-lights + @ $100000000 u<
	until

	uwidth
;

: fill-next-row { urow a-lights a-grid uwidth -- }
	urow uwidth * cells a-grid + to a-grid
	urow 1 = if
		a-grid uwidth 1- cells - @
	else
		a-grid uwidth 2* cells - @
	then
	a-grid uwidth cells - @
	a-lights next-edge-or-corner 0= if
		." No next cell!" cr abort
	then
	dup a-grid !

	uwidth 1 do
		a-grid i uwidth 1+ - cells + @
		swap cells a-lights + @
		i uwidth - cells a-grid + @ cells a-lights + @
		common-neighbor 0= if
			." No common neighbor!" cr abort
		then
		dup i cells a-grid + !
	loop
	drop
;

: fill-grid { a-lights unum-lights | unum-used a-grid a-row uwidth uheight -- a-grid uwidth uheight }
	a-lights unum-lights count-used to unum-used
	unum-used cells allocate throw to a-grid

	a-lights unum-lights a-grid fill-first-row to uwidth
	unum-used uwidth / to uheight

	uheight 1 do
		i a-lights a-grid uwidth fill-next-row
	loop

	a-grid uwidth uheight
;

: find-light { id a-grid uwidth uheight -- x y fok }
	a-grid
	uheight 0 do
		uwidth 0 do
			dup @ id = if
				drop i j true
				unloop unloop exit
			then
			cell+
		loop
	loop
	drop
	-1 -1 false
;

: transform { flags ux uy uwidth uheight -- ux uy }
	flags 1 and if
		uwidth 1- ux - to ux
	then
	flags 2 and if
		uheight 1- uy - to uy
	then
	flags 4 and if
		ux uy to ux to uy
	then
	ux uy
;

: part1 { a-grid uwidth uheight -- upart1 }
	uheight 2/ uwidth * uwidth 2/ + cells a-grid + @
;

47 30 2constant coord1
29 59 2constant coord2
56 35 2constant coord3

: v2+ ( ax ay bx by -- x y )
	rot + >r + r>
;

: v2- ( ax ay bx by -- x y )
	rot swap - >r - r>
;

: check-points { flags ux1 uy1 ux2 uy2 ux3 uy3 uwidth uheight -- fok }
	flags ux1 uy1 uwidth uheight transform coord1 2swap v2-
	flags ux2 uy2 uwidth uheight transform 2over v2+ coord2 d= 0= if 2drop false exit then
	flags ux3 uy3 uwidth uheight transform       v2+ coord3 d=
;

: part2 { a-grid uwidth uheight | x1 y1 x2 y2 x3 y3 -- x2026 y2026 }
	1 a-grid uwidth uheight find-light 0= throw to y1 to x1
	2 a-grid uwidth uheight find-light 0= throw to y2 to x2
	3 a-grid uwidth uheight find-light 0= throw to y3 to x3
	8 0 do
		i x1 y1 x2 y2 x3 y3 uwidth uheight check-points if
			i
			2026 a-grid uwidth uheight find-light 0= throw
			uwidth uheight transform
			i x1 y1 uwidth uheight transform coord1 2swap v2-
			v2+ unloop exit
		then
	loop
	abort
;

: run { c-path upath | a-grid a-lights unum-lights uwidth uheight -- ux uy upart1 }
	c-path upath read-entire-file
	parse-rows to unum-lights to a-lights
	a-lights unum-lights fill-grid to uheight to uwidth to a-grid
	a-grid uwidth uheight part2
	a-grid uwidth uheight part1
;

s" 6.txt" run
." Part 1: " . cr
." Part 2: " swap . . cr

