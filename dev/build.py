# Usage: python3 -I build.py <Epitaph.exe> <full path to the SwearFilter folder>. Compiles swear.c and entry.s, and writes Code.cs and ../PATCHES.txt.
import struct,subprocess,sys
from os.path import dirname,abspath,join
here=dirname(abspath(__file__)); d=open(sys.argv[1],'rb').read()
run=lambda *a:subprocess.check_call(a,cwd=here)
run('gcc','-c','-Os','-mabi=ms','-mgeneral-regs-only','-ffreestanding','-fPIC','-fvisibility=hidden','-fno-stack-protector','-mno-red-zone','-fno-asynchronous-unwind-tables',
    '-fno-tree-loop-distribute-patterns','-fno-jump-tables','-fcf-protection=none','-Wall','-Wextra','-Werror','swear.c','-o','/tmp/fc.o')
run('gcc','-c','entry.s','-o','/tmp/fe.o')
run('ld','-z','noexecstack','--no-warn-rwx-segments','-T','swear.ld','/tmp/fe.o','/tmp/fc.o','-o','/tmp/fm.elf'); run('objcopy','-O','binary','/tmp/fm.elf','/tmp/fm.bin')
b=open('/tmp/fm.bin','rb').read(); assert len(b)<=4096
rd=lambda a,n:d[a-0x140001000+0x400:][:n]                     # all addresses are in the code section, client 0.1.825a
BASE,AT=0x1406C2EA0,0x1406D7DF0
assert AT//8==(AT+4)//8                                       # ChaosGate changes at most 8 bytes in one aligned block
# What it relies on. The places that Party Chat Bubbles (8366, 8369) and Flash Mail (83F9) change are left out.
S=[('messages that arrived',AT,41),('each message',0x1406D836E,38),('text of a message',0x1406D848C,27),('text in the log',0x140797980,54)]
hx=lambda x:', '.join(f'0x{c:02X}' for c in x)
rows=lambda x,p,n=24:(',\n'+p).join(hx(x[i:i+n]) for i in range(0,len(x),n))
open(join(sys.argv[2],'Code.cs'),'w').write('''namespace SwearFilter;

// Written by dev/build.py from dev/swear.c and dev/entry.s. Do not edit.
internal static class Code
{
    /// <summary>The code for the game. Starts with where its first instruction and its table of addresses are.</summary>
    public static readonly byte[] Block =
    [
        %s
    ];

    /// <summary>What the game's code must look like for it, by distance from the function that lists a menu's entries.</summary>
    public static readonly (long At, byte[] Code)[] Expected =
    [
%s
    ];
}
'''%(rows(b,' '*8),'\n'.join(f'        // {k}\n        ({"-" if a<BASE else ""}0x{abs(a-BASE):X},\n        [\n            {rows(rd(a,n)," "*12)}\n        ]),' for k,a,n in S)))
with open(join(here,'../PATCHES.txt'),'w') as f:
    print('# Swear Filter, client 0.1.825a: hex start, length, what',file=f)
    print(f'{AT:X} 5 patched (jump to the addon\'s code)',file=f)
    for k,a,n in S: print(f'{a:X} {n} checked ({k})',file=f)
print(len(b),struct.unpack('<4I',b[:16]))
