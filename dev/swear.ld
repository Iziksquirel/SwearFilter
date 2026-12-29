SECTIONS { . = 0; .all : { *(.entry) *(.text*) *(.rodata*) *(.data*) *(.table) } /DISCARD/ : { *(.eh_frame*) *(.comment) *(.note*) } }
