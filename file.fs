: read-entire-fd { fd | c-buf ulen ucap -- c-buf ulen }
	4096 to ucap
	ucap allocate throw to c-buf

	begin
		ucap ulen - 4096 u< if
			ucap 2* to ucap
			c-buf ucap resize throw to c-buf
		then

		c-buf ulen + ucap ulen - fd read-file throw
	?dup while

		ulen + to ulen
	repeat

	c-buf ulen resize throw ulen
;

: read-entire-file { c-path upath | fd -- c-buf ulen }
	c-path upath r/o open-file throw to fd
	fd read-entire-fd
	fd close-file throw
;

