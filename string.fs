: find-first-char { c-src usrc ch -- uidx fok }
	usrc 0 ?do
		i chars c-src + c@ ch = if
			i true
			unloop exit
		then
	loop
	usrc false
;

: split-at-first-char { c-src usrc ch | usplit -- c-after uafter c-before ubefore fok }
	c-src usrc ch find-first-char swap to usplit if
		c-src usrc usplit 1+ /string
		c-src usplit true
	else
		c-src usrc usrc /string
		c-src usrc true
	then
;

: strip-char { c-src usrc c -- c-rest urest fok }
	usrc if
		c-src c@ c = if
			c-src usrc 1 chars /string true
			exit
		then
	then
	c-src usrc false
;

: strip-prefix { c-src usrc c-prefix uprefix -- c-rest urest fok }
	usrc uprefix < if c-src usrc false exit then
	c-src uprefix c-prefix uprefix compare if c-src usrc false exit then
	c-src usrc uprefix /string true
;

: consume-line ( c-src usrc -- c-rest urest c-word uword fok )
	$a split-at-first-char
;

: consume-number ( c-src usrc -- c-rest urest n fok )
	dup >r
	#0. 2swap >number 2swap
	d>s over r> u<
;

: consume-signed { c-src usrc | factor -- c-rest urest n fok }
	c-src usrc
	begin
		[char] + strip-char
	while
	repeat

	1 to factor
	begin
		[char] - strip-char
	while
		factor negate to factor
	repeat

	consume-number if
		factor * true
	else
		drop 2drop
		c-src usrc 0 false
	then
;

: consume-word ( c-src usrc -- c-rest urest c-word uword fok )
	bl split-at-first-char
;
