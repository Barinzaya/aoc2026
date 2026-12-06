include file.fs

: apply-bksp ( n -- n )
	10 /
;

: apply-oct { n | scale result -- n }
	0 to result
	1 to scale
	begin
		n
	while
		n 7 and scale * result + to result
		n 3 rshift to n
		scale 10 * to scale
	repeat
	result
;

: apply-sub { n old new -- n }
	n 1
	begin
		2dup / 10 mod old = if
			tuck new old - * + swap
		then
		10 *
		2dup u<
	until
	drop
;

: make-append ( n -- xt )
	>r :noname
	10 postpone literal
	postpone *
	r> postpone literal
	postpone +
	postpone ;
;

: make-bksp ( -- xt )
	['] apply-bksp
;

: make-div ( n -- xt )
	>r :noname
	r> postpone literal
	postpone /
	postpone ;
;

: make-mul ( n -- xt )
	>r :noname
	r> postpone literal
	postpone *
	postpone ;
;

: make-oct ( -- token )
	['] apply-oct
;

: make-sub ( old new -- token )
	2>r :noname
	2r> postpone 2literal
	postpone apply-sub
	postpone ;
;

: parse-button { c-data udata -- token }
	udata 0= throw
	c-data udata s" bksp" compare 0= if make-bksp exit then
	c-data udata s" oct" compare 0= if make-oct exit then

	c-data c@ [char] * = if
		#0. c-data udata 1 /string >number 0<> throw drop
		d>s make-mul exit
	then

	c-data c@ [char] / = if
		#0. c-data udata 1 /string >number 0<> throw drop
		d>s make-div exit
	then

	#0. c-data udata >number
	dup udata = throw
	dup 0> if
		2dup 2 min s" ->" compare 0<> throw
		2 /string
		#0. 2swap >number 0<> throw drop
		d>s >r d>s r> make-sub exit
	then

	2drop d>s make-append
;

: parse-buttons { c-data udata | a-tokens ulen ucap -- a-tokens unum-tokens }
	0 to ulen
	16 to ucap
	ucap cells allocate throw to a-tokens

	c-data udata
	begin
		s" [" search
	while
		1 /string
		2dup s" ]" search 0= throw
		2swap 2 pick -

		ulen ucap = if
			ucap 2* to ucap
			a-tokens ucap cells resize throw to a-tokens
		then

		parse-button
		ulen cells a-tokens + !
		ulen 1+ to ulen

		1 /string
	repeat
	2drop

	a-tokens ulen cells resize throw ulen
;

: part1 { a-tokens unum-tokens | step c-visited ulen -- upart1 }
	1024 to ulen
	ulen chars allocate throw to c-visited
	c-visited ulen chars erase
	1 c-visited c!

	4 1 do
		i to step
		ulen 0 do
			c-visited i chars + c@ step = if
				unum-tokens 0 do
					j i cells a-tokens + @ execute
					dup ulen u> if
						ulen
						begin
							2* 2dup u<
						until
						c-visited over chars resize throw to c-visited
						c-visited ulen chars + over ulen - chars erase
						to ulen
					then
					chars c-visited + dup c@ 0= if
						step 1+ swap c!
					else
						drop
					then
				loop
			then
		loop
	loop

	0
	ulen 0 do
		i chars c-visited + c@ 0<> i and +
	loop
	c-visited free throw
;

: part2 { a-tokens unum-tokens | c-visited ulen -- upart1 }
	10000 to ulen
	ulen chars allocate throw to c-visited
	c-visited ulen chars erase
	1 c-visited c!

	begin
		true
		ulen 0 do
			c-visited i chars + c@ if
				unum-tokens 0 do
					j i cells a-tokens + @ execute
					dup ulen u< if
						chars c-visited + dup c@ if
							drop
						else
							1 swap c!
							drop false
						then
					else
						drop
					then
				loop
			then
		loop
	until

	0
	ulen 0 do
		i chars c-visited + c@ 0<> i and +
	loop
	c-visited free throw
;

s" 5.txt" read-entire-file
2dup parse-buttons
2dup part1 ." Part 1: " . cr
2dup part2 ." Part 2: " . cr
drop free throw
drop free throw

