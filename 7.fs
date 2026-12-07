include file.fs
include string.fs

: mix2 ( a b -- hash )
	\ wyhash
	$8bb84b93962eacc9 xor swap $2d358dccaa6c78a5 xor um*
	$8bb84b93962eacc9 xor swap $2d358dccaa6c78a5 xor um* xor
;

begin-structure point-map
	field: point-map.a-data
	field: point-map.ulen
	field: point-map.ucap
end-structure

begin-structure point
	field: point.uid
	field: point.kind
	field: point.ref
	field: point.x
	field: point.y
end-structure

: -point-map-msi { uid a-map | umask uhash -- umask ustep uindex }
	a-map point-map.ucap @ 1- dup to umask
	a-map point-map.a-data @ uid mix2 to uhash
	uhash umask 1+ / umask and 1 or
	uhash umask and
;

: point-map-find { uid a-map | a-data umask ustep upos -- a-point ffound }
	a-map point-map.ucap @ 0= if 0 false exit then
	a-map point-map.a-data @ to a-data
	uid a-map -point-map-msi to upos to ustep to umask

	begin
		upos point * a-data +
		dup point.uid @ case
			0 of false exit endof
			uid of true exit endof
		endcase
		drop
		upos ustep + umask and to upos
	again
;

: -point-map-grow { a-map | a-old-data uold-cap a-new-data unew-cap -- }
	a-map point-map.a-data @ to a-old-data
	a-map point-map.ucap @ to uold-cap

	uold-cap 8 2dup u< if swap then drop 2* to unew-cap
	unew-cap point * dup allocate throw to a-new-data
	a-new-data swap erase

	a-new-data a-map point-map.a-data !
	unew-cap a-map point-map.ucap !

	uold-cap if
		a-old-data
		uold-cap 0 do
			dup point.uid @ ?dup if
				a-map point-map-find drop
				over swap point move
			then
			point +
		loop
		drop

		a-old-data free throw
	then
;

: point-map-init ( a-map -- )
	point-map erase
;

: point-map-destroy ( a-map -- )
	point-map.a-data @ ?dup if
		free throw
	then
;

: point-map-entry { uid a-map -- a-point fnew }
	uid a-map point-map-find if
		true exit
	then

	a-map point-map.ulen dup @ 1+
	tuck swap !
	a-map point-map.ucap @ dup 2 rshift -
	u< if
		uid over point.uid !
		true exit
	then
	drop

	a-map -point-map-grow

	uid a-map point-map-find drop
	uid over point.uid !
	true
;

align create points
	point-map allot

: name-to-uid { c-name uname -- uid }
	0
	uname 1 cells 2dup u> if swap then drop 0 ?do
		8 lshift
		i chars c-name + c@ or
	loop
;

: evaluate-point { uid | a-point -- x y fok }
	uid points point-map-find 0= if drop 0 0 false exit then to a-point
	a-point point.kind @ case
		0 of a-point point.x @ a-point point.y @ true endof
		1 of
			a-point point.x @ recurse 0= if false exit then
			a-point point.y @ recurse 0= if 2swap 2drop false exit then
			rot + 2/
			>r + 2/ r> true
		endof
		2 of
			a-point point.ref @ recurse 0= if false exit then
			a-point point.x @
			a-point point.y @
			rot + >r + r> true
		endof
		." Bad kind: " . cr
		abort
	endcase
;

: parse-points { c-data udata | uid a-point x y -- }
	c-data udata
	begin
		consume-line
	while
		dup
	while
		consume-word 0= throw
		name-to-uid points point-map-entry drop to a-point

		s" is " strip-prefix 0= throw
		s" at " strip-prefix if
			0 a-point point.kind !
			consume-number 0= throw a-point point.x !
			[char] , strip-char 0= throw
			consume-number 0= throw a-point point.y !
		else s" between " strip-prefix if
			1 a-point point.kind !
			consume-word 0= throw
			name-to-uid a-point point.x !
			s" and " strip-prefix 0= throw
			consume-word 0= throw
			name-to-uid a-point point.y !
		else 
			2 a-point point.kind !
			consume-signed 0= throw a-point point.x !
			[char] , strip-char 0= throw
			consume-signed 0= throw a-point point.y !
			s"  from " strip-prefix 0= throw
			consume-word 0= throw
			name-to-uid a-point point.ref !
		then then
		0<> throw drop
	repeat then
	2drop 2drop
;

: part1 ( -- x y )
	[ s" SHOVEL" name-to-uid ] literal evaluate-point 0= throw
;

s" 7.txt" read-entire-file
points point-map-init
2dup parse-points
drop free throw

part1
." Part 1: " swap . ." , " . cr

points point-map-destroy
