// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class AvatarPose // TypeDefIndex: 1947
{
	// Fields
	public Vector3 headPos; // 0x10
	public Vector3 velocity; // 0x1C
	public Quaternion headRot; // 0x28
	public float floorY; // 0x38
	public float standing; // 0x3C
	public float verticalSpeed; // 0x40
	public float armSpan; // 0x44
	public float talk; // 0x48
	public float jumpCharge; // 0x4C
	public bool grounded; // 0x50
	public bool hanging; // 0x51
	public bool hot; // 0x52
	public bool seated; // 0x53
	public AvatarHand left; // 0x54
	public AvatarHand right; // 0x7C

	// Methods

	public void .ctor()
	{
		int iVar1;
		undefined4 uVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		Il2CppClass *pIVar4;

		pIVar3 = UnityEngine_Quaternion_TypeInfo.interfaceOffsets;
		iVar1 = pIVar3.offset;
		uVar2 = *(undefined4 *)&pIVar3.field_0xc;
		pIVar4 = pIVar3.interfaceType;
		this.standing = 1.6;
		this.grounded = true;
		(this.headRot).z = (float)iVar1;
		(this.headRot).w = (float)uVar2;
		*(Il2CppClass **)&this.headRot = pIVar4;
		return;
	}
}

