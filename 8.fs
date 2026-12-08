include file.fs
include string.fs

: parse-input ( c-data udata -- c-seed useed ustart ulen )
	s" Seed: " strip-prefix 0= throw
	consume-line 0= throw 2>r
	s" Password start: " strip-prefix 0= throw
	consume-number 0= throw 1- >r
	consume-line 0= throw 2drop
	s" Password length: " strip-prefix 0= throw
	consume-number 0= throw >r
	2drop r> r> 2r> 2swap swap
;

: isqrt ( u -- u )
	>r 0 1
	begin
		dup 2* dup dup * r@ u> 0=
	while
		nip
	repeat
	drop
	begin
		?dup
	while
		2dup or dup dup * r@ u> if
			drop
		else
			swap rot drop
		then
		2/
	repeat
	r> drop
;

: test-isqrt ( -- )
	0 isqrt 0 <> throw
	4 1 do i isqrt 1 <> throw loop
	9 4 do i isqrt 2 <> throw loop
	16 9 do i isqrt 3 <> throw loop
	25 16 do i isqrt 4 <> throw loop
	36 25 do i isqrt 5 <> throw loop
	49 36 do i isqrt 6 <> throw loop
	64 49 do i isqrt 7 <> throw loop
	81 64 do i isqrt 8 <> throw loop
	100 81 do i isqrt 9 <> throw loop
;
test-isqrt

: triangle-level ( n -- n )
	3 lshift isqrt 1+ 2/
;

: triangle-number ( n -- n )
	dup 1+ * 2/
;

: map-index ( upos useed -- upos )
	1- >r
	begin
		dup r@ u>
	while
		r@ -
		dup triangle-level tuck triangle-number swap - + 1-
	repeat
	r> drop
;

: run { c-data udata | c-seed useed ustart ulen -- }
	c-data udata parse-input to ulen to ustart to useed to c-seed

	ulen 0 do
		ustart i + useed map-index chars c-seed + c@ emit
	loop
	cr

	ulen 0 do
		100000000000000 ustart + i + useed map-index chars c-seed + c@ emit
	loop
	cr
;

s" 8.txt" read-entire-file
2dup run
drop free throw

