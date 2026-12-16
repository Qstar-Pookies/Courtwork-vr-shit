// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public sealed class BlasterSpec // TypeDefIndex: 1979
{
	// Fields
	public BlasterId id; // 0x10
	public string key; // 0x18
	public string title; // 0x20
	public bool auto; // 0x28
	public bool rocket; // 0x29
	public float gap; // 0x2C
	public float speed; // 0x30
	public float spread; // 0x34
	public float kick; // 0x38
	public float kickAngle; // 0x3C
	public float slide; // 0x40
	public float haptic; // 0x44
	public float pitch; // 0x48
	public float mass; // 0x4C
	public float wound; // 0x50
	public int tracerEvery; // 0x54
	private static readonly BlasterSpec[] all; // 0x0

	// Properties
	public static int Count { get; }

	// Methods

	public static int get_Count()
	{
		Il2CppClass *pIVar1;

		if (*(int *)&SunsetCourt_BlasterSpec_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar1 = SunsetCourt_BlasterSpec_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar1 != null) {
			return *(int *)&pIVar1.namespaze;
		}
		ThrowNullReferenceException();
	}

	public static BlasterSpec Of(BlasterId id)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_BlasterSpec_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BlasterSpec_TypeInfo,method);
		}
		pIVar3 = SunsetCourt_BlasterSpec_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar3 != null) {
			uVar2 = *(uint *)&pIVar3.namespaze - 1;
			uVar1 = (uint)id;
			if ((int)uVar2 <= (int)(uint)id) {
				uVar1 = uVar2;
			}
			if (uVar1 < *(uint *)&pIVar3.namespaze) {
				return (&(pIVar3.byval_arg).data)[(int)uVar1];
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static BlasterSpec At(int i)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_BlasterSpec_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BlasterSpec_TypeInfo,method);
		}
		pIVar3 = SunsetCourt_BlasterSpec_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar3 != null) {
			uVar2 = *(uint *)&pIVar3.namespaze - 1;
			uVar1 = i;
			if ((int)uVar2 <= i) {
				uVar1 = uVar2;
			}
			uVar2 = 0;
			if (-1 < i) {
				uVar2 = uVar1;
			}
			if (uVar2 < *(uint *)&pIVar3.namespaze) {
				return (&(pIVar3.byval_arg).data)[(int)uVar2];
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		return;
	}

	private static void .cctor()
	{
		Il2CppObject *this;
		void **ppvVar1;

		func_0x02614ff8(SunsetCourt_BlasterSpec___TypeInfo,4);
		this = func_0x02615454(SunsetCourt_BlasterSpec_TypeInfo);
		System_Object.ctor(this);
		if (this != null) {
			*(undefined1 *)&this[1].klass = 0;
			ppvVar1 = &this[1].monitor;
			*ppvVar1 = "Jumpshot";
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)ppvVar1 >> 0xc & 0x3f), ((ulong)ppvVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

