: parse-number ( c-src usrc -- n fok )
	#0. 2swap >number nip >r 0= r> 0= and
;

: sort2@ ( ui uj a-ref -- uimin uimax )
	>r over cells r@ + @ over cells r> + @ < if
		swap
	then
;

: run { | a-freq fd upt1 upt2 -- upt2 upt1 }
	s" 1.txt" r/o open-file throw to fd
	1000 cells allocate throw to a-freq
	a-freq 1000 cells erase
	begin
		pad dup 84 fd read-line throw
	while
		dup 84 = throw
		parse-number 0= throw
		cells a-freq + 1 swap +!
	repeat
	2drop

	0 0 0
	1000 1 do
		i a-freq sort2@ drop
		a-freq sort2@
		>r a-freq sort2@ r>
	loop

	dup >r * * r> swap to upt1
	dup dup
	1000 1 do
		i cells a-freq + @ 0<> if
			i a-freq sort2@ swap drop
			a-freq sort2@ swap
			>r a-freq sort2@ swap r>
		then
	loop
	* * to upt2
	
	a-freq free throw
	fd close-file throw

	upt2 upt1
;

run
." Part 1: " . cr
." Part 2: " . cr

