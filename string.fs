: find-first-char { c-src usrc ch -- uidx fok }
	usrc 0 ?do
		i chars c-src + c@ ch = if
			i true
			unloop exit
		then
	loop
	usrc false
;

: consume-number ( c-src usrc -- c-rest urest n fok )
	dup >r
	#0. 2swap >number 2swap
	d>s over r> u<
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

: strip-prefix { c-src usrc c-prefix uprefix -- c-rest urest fok }
	usrc uprefix < if c-src usrc false exit then
	c-src uprefix c-prefix uprefix compare if c-src usrc false exit then
	c-src usrc uprefix /string true
;
