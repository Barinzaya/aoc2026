include file.fs
include string.fs

: common-color ( a b -- comm )
	over [char] ? = if nip exit then
	dup [char] ? = if drop exit then
	2dup <> if 2drop 0 exit then
	drop
;

: has-common-color { c-str ustr step -- fok }
	step 0 do
		[char] ?
		ustr i do
			c-str i chars + c@ common-color ?dup 0= if
				false unloop unloop exit
			then
		step +loop
		drop
	loop
	true
;

: num-instructions { c-str ustr -- uinstructions }
	ustr 0= if 0 exit then
	ustr 1 ?do
		c-str ustr i has-common-color if
			i unloop exit
		then
	loop
	ustr
;

: part1 { c-data udata -- upart1 }
	0
	begin
		udata
	while
		c-data udata $a split-at-first-char drop
		2swap to udata to c-data
		num-instructions +
	repeat
;

: part2 { c-data udata -- upart2 }
	0
	udata 0 ?do
		c-data i + c@
		dup $a = if
			drop
		else
			over c-data + c!
			1+
		then
	loop
	c-data swap num-instructions
;

s" 4.txt" read-entire-file
." Part 1: " 2dup part1 . cr
." Part 2: " 2dup part2 . cr
drop free throw
