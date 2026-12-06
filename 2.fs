: align-to-color ( udist ucolor -- unew-dist )
	tuck - 6 + dup 6 mod - +
;

: char-to-color ( char -- ucolor fok )
	case
		[char] r of 0 true endof
		[char] o of 1 true endof
		[char] y of 2 true endof
		[char] g of 3 true endof
		[char] b of 4 true endof
		[char] v of 5 true endof
		0 false
	endcase
;

: run { c-file ufile | fd -- upart2 upart1 }
	c-file ufile r/o open-file throw to fd
	align
	6 0 do
		0 i cells here + !
	loop

	0
	begin
		pad 84 fd read-file throw
	?dup while
		0 do
			pad i chars + c@ char-to-color if
				1 over cells here + +!
				align-to-color
			else
				drop
			then
		loop
	repeat
	fd close-file throw

	0
	6 0 do
		i . i cells here + @ . cr
		6 i - 6 mod
		dup cells here + @ ?dup if
			>r align-to-color r> 1- 6 * +
		else
			drop
		then
		.s
	loop
	swap
;

s" 2.txt" run
." Part 1: " . cr
." Part 2: " . cr

