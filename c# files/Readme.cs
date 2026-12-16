// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class Readme.Section // TypeDefIndex: 1847
{
	// Fields
	public string heading; // 0x10
	public string text; // 0x18
	public string linkText; // 0x20
	public string url; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
public class Readme : ScriptableObject // TypeDefIndex: 1848
{
	// Fields
	public StyleSheet commonStyle; // 0x18
	public StyleSheet darkStyle; // 0x20
	public StyleSheet lightStyle; // 0x28
	public Texture2D icon; // 0x30
	public string title; // 0x38
	public Readme.Section[] sections; // 0x40

	// Methods

	public void .ctor()
	{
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

