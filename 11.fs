include file.fs
include string.fs

: assert ( fok -- )
	0= if 0 / then
;

: test-cmp ( cmpval cmpop acc -- fmatch )
	swap case
		0 of 2drop true endof
		1 of > endof
		2 of < endof
		false assert
	endcase
;

: parse-instruction ( c-inst uinst -- add mul cmpval cmpop )
	s" acc = " strip-prefix assert
	s" acc + " strip-prefix if
		consume-signed assert 1 2swap
	else
		consume-signed assert -1 2swap
		s"  - acc" strip-prefix assert
	then

	s"  if acc " strip-prefix if
		over c@ case
			[char] < of 1 >r endof
			[char] > of 2 >r endof
			false assert
		endcase
		1 /string
		bl strip-char assert
		consume-signed assert
		r> 2swap
	else
		0 0 2swap
	then

	0= assert
	drop
;

: part1 ( c-data udata -- upart1 )
	2026 >r
	begin
		consume-line
		over 0> and
	while
		parse-instruction
		r@ test-cmp if
			r> * + >r
		else
			2drop
		then
	repeat
	2drop 2drop
	r>
;

: run ( c-path upath -- )
	read-entire-file
	2dup part1
	." Part 1: " . cr
	drop free throw
;

." Example: " cr
s" 11_ex.txt" run
cr

." Problem " cr
s" 11.txt" run
cr

.s
