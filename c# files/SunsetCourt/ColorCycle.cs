// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
[RequireComponent(typeof(Renderer))]
public class ColorCycle : MonoBehaviour // TypeDefIndex: 1989
{
	// Fields
	public int[] materialIndices; // 0x20
	public float speed; // 0x28
	public float saturation; // 0x2C
	public float intensity; // 0x30
	public float hueOffset; // 0x34
	[Tooltip("Pulse brightness as well as hue.")]
	public bool pulse; // 0x38
	private Material[] mats; // 0x40
	private static readonly int Emission; // 0x0
	private static readonly int BaseColor; // 0x4

	// Methods

	private void Start()
	{
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_Material_array *pUVar1;
		UnityEngine_Material_array **ppUVar2;

		__this_00 =  UnityEngine_Component.GetComponent<__Canon>(this, Method_UnityEngine_Component_GetComponent<Renderer>__);
		if (__this_00 != null) {
			pUVar1 = UnityEngine_Renderer.get_materials(__this_00);
			ppUVar2 = &this.mats;
			*ppUVar2 = pUVar1;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)ppUVar2 >> 0xc & 0x3f), ((ulong)ppUVar2 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		uint uVar1;
		bool bVar2;
		System_Int32_array *pSVar3;
		UnityEngine_Material_array *pUVar4;
		int iVar5;
		UnityEngine_Material_o *__this_00;
		ulong uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Color_o UVar10;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;

		if (this.mats == null) {
			return;
		}
		fVar7 = UnityEngine_Time.get_time();
		pSVar3 = this.materialIndices;
		if (pSVar3 != null) {
			uVar6 = 0;
			bVar2 = false;
			do {
				iVar5 = (int)pSVar3.Length;
				if ((long)iVar5 <= (long)uVar6) {
					return;
				}
				if ((pSVar3.Length & 0xffffffff) <= uVar6) goto LAB_029f2198;
				uVar1 = pSVar3[uVar6];
				if (-1 < (int)uVar1) {
					if (this.mats == null) break;
					if ((int)uVar1 < (int)this.mats.Length) {
						fVar8 = (float)(int)uVar6 / (float)iVar5 + this.hueOffset + fVar7 * this.speed;
						fVar8 = fVar8 - (float)(int)fVar8;
						fVar9 = 0.0;
						if ((0.0 <= fVar8) && (fVar9 = fVar8, 1.0 < fVar8)) {
							fVar9 = 1.0;
						}
						fVar8 = 1.0;
						UVar10 = UnityEngine_Color.HSVToRGB(fVar9,this.saturation,1.0,true);
						if (this.pulse != false) {
							fVar9 = (float)func_0x05c33a30(fVar7 * 3.0 + (float)(int)uVar6);
							fVar8 = fVar9 * 0.45 + 0.55;
						}
						pUVar4 = this.mats;
						if (pUVar4 == null) break;
						if ((uint)pUVar4.Length <= uVar1) {
		LAB_029f2198:
							ThrowIndexOutOfRangeException();
						}
						__this_00 = pUVar4[uVar1];
						if (!bVar2) {
							if (*(int *)&SunsetCourt_ColorCycle_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						if (__this_00 == null) break;
						fVar9 = this.intensity;
						value.a = fVar8 * UVar10.a * fVar9;
						value.b = fVar8 * UVar10.b * fVar9;
						value.g = fVar8 * UVar10.g * fVar9;
						value.r = fVar8 * UVar10.r * fVar9;
						UnityEngine_Material.SetColor(__this_00, *(int *)&SunsetCourt_ColorCycle_TypeInfo.interfaceOffsets.interfaceType,value);
						pUVar4 = this.mats;
						if (pUVar4 == null) break;
						if ((uint)pUVar4.Length <= uVar1) goto LAB_029f2198;
						if (pUVar4[uVar1] == null) break;
						value_00.a = UVar10.a * 0.6;
						value_00.b = UVar10.b * 0.6;
						value_00.g = UVar10.g * 0.6;
						value_00.r = UVar10.r * 0.6;
						UnityEngine_Material.SetColor(pUVar4[uVar1], *(int *)((long)&SunsetCourt_ColorCycle_TypeInfo.interfaceOffsets. interfaceType + 4),value_00);
						pSVar3 = this.materialIndices;
					}
				}
				uVar6 = uVar6 + 1;
			} while (pSVar3 != null);
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Int32_array *pSVar1;

		pSVar1 = func_0x02614ff8(int___TypeInfo,1);
		this.materialIndices = pSVar1;
		func_0x02614f88();
		this.speed = 0.12;
		this.saturation = 0.85;
		this.intensity = 2.6;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_EmissionColor");
		*(int *)&SunsetCourt_ColorCycle_TypeInfo.interfaceOffsets.interfaceType = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_BaseColor");
		*(int *)((long)&SunsetCourt_ColorCycle_TypeInfo.interfaceOffsets.interfaceType + 4) = iVar1;
		return;
	}
}

