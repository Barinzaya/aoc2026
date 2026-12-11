include grid.fs

: pack-xy ( ux uy -- packed )
	32 lshift or
;

: unpack-xy ( packed -- ux uy )
	dup $ffffffff and
	swap 32 rshift
;

create neighbor-offsets
	$10 c, $21 c, $12 c, $01 c,

: assert ( fok -- )
	0= if 0 / then
;

: neighbor ( x y uside -- x y )
	chars neighbor-offsets + c@ tuck
	$f and 1- + >r
	4 rshift 1- + r>
;

: #r ( xd -- xd )
	\ PForth doesn't have d0=
	2dup #0. d= if
		bl hold
	else
		#
	then
;

: .dist ( u -- )
	dup -1 = if
		drop ."   - "
	else
		s>d <# bl hold # #r #r #> type
	then
;

: find-cells { c-grid uwidth uheight needle | a-found unum-found ucap-found -- a-found unum-found }
	0 to unum-found
	16 to ucap-found
	ucap-found cells allocate throw to a-found

	uheight 0 do
		uwidth 0 do
			i j c-grid uwidth uheight grid@ needle = if
				unum-found ucap-found = if
					ucap-found 2* to ucap-found
					a-found ucap-found cells resize throw to a-found
				then
				i j pack-xy
				unum-found cells a-found + !
				unum-found 1+ to unum-found
			then
		loop
	loop

	a-found unum-found cells resize throw unum-found
;

: is-traversable ( cell -- ftraversable )
	case
		[char] # of false endof
		[char] . of true endof
		[char] @ of true endof
		[char] S of true endof
		." Unknown cell type: " dup emit space hex . cr false assert
	endcase
;

: find-distances { ux uy c-grid uwidth uheight | a-distances a-pending uread uwrite umask usteps -- a-distances }
	uwidth uheight * cells dup allocate throw tuck to a-distances -1 fill
	0 ux uy uwidth uheight grid-index assert cells a-distances + !

	0 to uread
	1 to uwrite
	$f to umask
	umask 1+ cells allocate throw to a-pending
	ux uy pack-xy a-pending !

	begin
		uread uwrite <>
	while
		uread dup 1+ to uread
		umask and cells a-pending + @
		unpack-xy to uy to ux
		ux uy uwidth uheight grid-index assert
		cells a-distances + @ 1+ to usteps

		4 0 do
			ux uy i neighbor
			2dup uwidth uheight grid-index assert
			dup chars c-grid + c@ is-traversable if
				cells a-distances + dup @ usteps u> if
					usteps swap !
					pack-xy
					uwrite uread - umask u> if
						uread umask and to uread
						uread umask 2 + to uwrite
						umask 2* 1+ to umask
						a-pending umask 1+ cells resize throw to a-pending
						a-pending a-pending umask 2/ 1+ cells + uread cells move
					then
					a-pending uwrite umask and cells + !
					uwrite 1+ to uwrite
				else
					drop 2drop
				then
			else
				drop 2drop
			then
		loop
	repeat

	a-pending free throw
	a-distances
;

: part1 { c-grid uwidth uheight | a-robots unum-robots a-shelters unum-shelters a-distances -- uproduct }
	c-grid uwidth uheight [char] @ find-cells to unum-robots to a-robots
	c-grid uwidth uheight [char] S find-cells to unum-shelters to a-shelters
	unum-robots cells allocate throw to a-distances

	0
	unum-robots 0 ?do
		i cells a-robots + @ unpack-xy c-grid uwidth uheight find-distances

		unum-shelters 0 do
			i cells a-shelters + @ unpack-xy uwidth uheight grid-index assert
			cells over + @
			dup -1 = if
				drop 
			else
				rot + swap
				leave
			then
		loop

		free throw
	loop

	a-distances free throw
	a-shelters free throw
	a-robots free throw
;

: run { c-path upath | fd c-grid uwidth uheight -- upart1 }
	c-path upath r/o open-file throw to fd
	1
	begin
		fd read-grid to uheight to uwidth dup to c-grid
	while
		c-grid uwidth uheight part1 *
		c-grid free throw
	repeat
	fd close-file throw
;

." Example:" cr
s" 10_ex.txt" run
." Part 1: " . cr
cr

." Problem:" cr
s" 10.txt" run
." Part 1: " . cr
cr

.s
