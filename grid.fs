: grid-index { ux uy uw uh -- ui fok }
	uy uw * ux +
	ux uw u< uy uh u< and
;

: grid! { content ux uy c-grid uw uh -- }
	content
	ux uy uw uh grid-index 0= throw
	chars c-grid + c!
;

: grid@ { ux uy c-grid uw uh -- content }
	ux uy uw uh grid-index 0= if
		drop 0
	else
		chars c-grid + c@
	then
;

: taxicab-distance ( ux1 uy1 ux2 uy2 -- udistance )
	rot
	2dup u< if swap then - >r
	2dup u< if swap then - r> +
;

: read-grid { fd | c-grid ugrid-len ugrid-cap uw uh -- c-grid uw uh }
	0 to ugrid-len
	4096 to ugrid-cap
	ugrid-cap allocate throw to c-grid

	0 to uw
	0 to uh

	begin
		ugrid-cap ugrid-len - uw 1+ u< if
			ugrid-cap 2*
			c-grid over resize throw to c-grid to ugrid-cap
		then

		c-grid ugrid-len chars + ugrid-cap ugrid-len - fd read-line throw
	while
		dup
	while
		dup uw <> uw 0<> and throw
		to uw
		uw ugrid-len + to ugrid-len
		uh 1+ to uh
	repeat then
	drop

	ugrid-len if
		c-grid ugrid-len resize throw
	else
		c-grid free throw
		0
	then
	uw uh
;

: load-grid ( c-name uname-len -- c-grid uw uh )
	r/o open-file throw >r
	r@ read-grid
	r> close-file throw
;
