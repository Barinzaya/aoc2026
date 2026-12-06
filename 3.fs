include grid.fs

: is-tree ( cell -- ftree )
	[char] # =
;

: count-grid-squares { x y c-grid uw uh -- ucount }
	0
	x y c-grid uw uh grid@ is-tree if
		uw x - uh y - min 1 ?do
			x i + y     c-grid uw uh grid@ is-tree
			x     y i + c-grid uw uh grid@ is-tree and
			x i + y i + c-grid uw uh grid@ is-tree and
			1 and +
		loop
	then
;

: count-rotated-squares { x y c-grid uw uh -- ucount }
	0
	x y c-grid uw uh grid@ is-tree if
		uw x - 1 ?do
			uh y - i min y i min negate do
				x j + y i + c-grid uw uh grid@ is-tree
				x i - y j + c-grid uw uh grid@ is-tree and
				x i - j + y i + j + c-grid uw uh grid@ is-tree and
				1 and +
			loop
		loop
	then
;

: part1 { c-grid uw uh -- uresult }
	0
	uh 0 do
		uw 0 do
			i j c-grid uw uh count-grid-squares +
		loop
	loop
;

: part2 { c-grid uw uh -- uresult }
	0
	uh 0 do
		uw 0 do
			i j c-grid uw uh count-rotated-squares +
		loop
	loop
;

: run { c-path upath | c-grid uw uh -- uresult }
	c-path upath load-grid to uh to uw to c-grid
	c-grid uw uh part1
	c-grid uw uh part2
	c-grid free throw
	swap
;

s" 3.txt" run
." Part 1: " . cr
." Part 2: " . cr
