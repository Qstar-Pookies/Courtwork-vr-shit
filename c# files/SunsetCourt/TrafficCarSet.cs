// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class TrafficCarSet.Car // TypeDefIndex: 2648
{
	// Fields
	public string name; // 0x10
	public Mesh body; // 0x18
	public Mesh wheel; // 0x20
	public Vector3[] wheels; // 0x28
	public float wheelRadius; // 0x30
	public Vector3 headL; // 0x34
	public Vector3 headR; // 0x40
	public Vector3 tailL; // 0x4C
	public Vector3 tailR; // 0x58
	public Vector3 size; // 0x64
	public bool bus; // 0x70
	public bool classic; // 0x71
	public float weight; // 0x74

	// Methods

	public void .ctor()
	{
		UnityEngine_Vector3_array *pUVar1;

		pUVar1 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,4);
		this.wheels = pUVar1;
		func_0x02614f88();
		this.weight = 1.0;
		this.wheelRadius = 0.33;
		return;
	}
}

// Namespace: SunsetCourt
public class TrafficCarSet : ScriptableObject // TypeDefIndex: 2649
{
	// Fields
	public TrafficCarSet.Car[] cars; // 0x18

	// Methods

	public void .ctor()
	{
		SunsetCourt_TrafficCarSet_Car_array *pSVar1;

		pSVar1 =  func_0x02614ff8(SunsetCourt_TrafficCarSet_Car___TypeInfo,0);
		this.cars = pSVar1;
		func_0x02614f88();
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		System_Object.ctor(this);
		if (pcRam00000000063b9d28 == (code *)0x0) {
			pcRam00000000063b9d28 = (code *)func_0x02614fa0(&UNK_0114c5a7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
		}
		(*pcRam00000000063b9d28)(this);
		return;
	}
}

