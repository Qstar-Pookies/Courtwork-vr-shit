// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class BallSurface : MonoBehaviour // TypeDefIndex: 1973
{
	// Fields
	public SurfaceKind kind; // 0x20
	[Tooltip("Ball rebound ratio off this surface. Negative = use the physics materials as they are.")]
	public float restitution; // 0x24

	// Methods

	public void .ctor()
	{
		this.restitution = -1.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

