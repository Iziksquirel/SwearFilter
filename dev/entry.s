# Start of the block: where the code and the table of addresses are.
.intel_syntax noprefix
.section .entry,"ax"
.long arrived, T, 0, 0
# 0x1406C40E0: the game is about to go through the chat messages that have just arrived, to log them and make bubbles.
# [rbp+0x1428] = what arrived: messages at +0x50, how many at +0x58
arrived:
    push rcx
    push rdx
    push r8
    push r9
    push r10
    push r11
    sub rsp, 0x20
    mov rax, [rbp+0x1428]
    mov rcx, [rax+0x50]
    mov rdx, [rax+0x58]
    mov r8, [rip+T]
    mov r8, [r8]
    call filter
    add rsp, 0x20
    pop r11
    pop r10
    pop r9
    pop r8
    pop rdx
    pop rcx
    mov rax, [rbp+0x1428]
    jmp [rip+T+8]
.section .table,"a"
.globl T
.hidden T
.balign 8
T: .fill 2, 8, 0
