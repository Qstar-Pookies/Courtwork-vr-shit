// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
[RequireComponent(typeof(Renderer))]
public class ChaseLights : MonoBehaviour // TypeDefIndex: 1987
{
	// Fields
	public int slotA; // 0x20
	public int slotB; // 0x24
	public float period; // 0x28
	public Color color; // 0x2C
	public float bright; // 0x3C
	public float dim; // 0x40
	private Material[] mats; // 0x48
	private static readonly int Emission; // 0x0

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
		int iVar1;
		undefined4 uVar2;
		UnityEngine_Material_array *pUVar3;
		UnityEngine_Material_o *pUVar4;
		long lVar5;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		float fVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Color_o value;
		float fStack_40;
		float fStack_3c;
		float fStack_38;
		float fStack_34;

		if (this.mats != null) {
			iVar1 = this.slotA;
			if (this.slotA <= this.slotB) {
				iVar1 = this.slotB;
			}
			if (iVar1 < (int)this.mats.Length) {
				fVar6 = UnityEngine_Time.get_time();
				fVar16 = this.period;
				fVar11 = fVar16 + fVar16;
				fVar6 = fVar6 - fVar11 * (float)(int)(fVar6 / fVar11);
				fVar17 = 0.0;
				if ((0.0 <= fVar6) && (fVar17 = fVar6, fVar11 < fVar6)) {
					fVar17 = fVar11;
				}
				pUVar3 = this.mats;
				if (pUVar3 != null) {
					if ((uint)pUVar3.Length <= (uint)this.slotA) {
		LAB_029f1100:
						ThrowIndexOutOfRangeException();
					}
					pUVar4 = pUVar3[this.slotA];
					if (*(int *)&SunsetCourt_ChaseLights_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (pUVar4 != null) {
						uVar14 = (this.color).b;
						uVar15 = (this.color).a;
						uVar12 = (this.color).r;
						uVar13 = (this.color).g;
						lVar5 = 0x3c;
						if (fVar16 <= fVar17) {
							lVar5 = 0x40;
						}
						fVar6 = *(float *)((long)&this.klass + lVar5);
						value.r = (float)uVar12 * fVar6;
						value.g = (float)uVar13 * fVar6;
						value.a = (float)uVar15 * fVar6;
						value.b = (float)uVar14 * fVar6;
						UnityEngine_Material.SetColor(pUVar4,*(int *)&SunsetCourt_ChaseLights_TypeInfo.interfaceOffsets. interfaceType,value);
						pUVar3 = this.mats;
						if (pUVar3 != null) {
							if ((uint)pUVar3.Length <= (uint)this.slotB) goto LAB_029f1100;
							pUVar4 = pUVar3[this.slotB];
							if (pUVar4 != null) {
								uVar9 = (this.color).b;
								uVar10 = (this.color).a;
								uVar7 = (this.color).r;
								uVar8 = (this.color).g;
								lVar5 = 0x40;
								if (fVar16 <= fVar17) {
									lVar5 = 0x3c;
								}
								fStack_34 = *(float *)((long)&this.klass + lVar5);
								fStack_40 = (float)uVar7 * fStack_34;
								fStack_3c = (float)uVar8 * fStack_34;
								fStack_38 = (float)uVar9 * fStack_34;
								fStack_34 = (float)uVar10 * fStack_34;
								uVar2 = *(undefined4 *) &SunsetCourt_ChaseLights_TypeInfo.interfaceOffsets.interfaceType;
								if (pUVar4 != null) {
									lVar5 = pUVar4.m_CachedPtr;
									if (lVar5 == 0) {
										FUN_05931ee8(pUVar4,0);
									}
									if (*(int *)&UnityEngine_Material_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									if (pcRam00000000063b8f98 == (code *)0x0) {
										pcRam00000000063b8f98 = (code *)func_0x02614fa0(&UNK_0116ad9c /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
									}
									(*pcRam00000000063b8f98)(lVar5,uVar2,&fStack_40);
									return;
								}
								ThrowNullReferenceException();
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void .ctor()
	{
		this.slotB = 1;
		(this.color).g = 0.85;
		(this.color).b = 0.6;
		this.period = 0.45;
		(this.color).r = 1.0;
		*(undefined8 *)&(this.color).a = 0x40c000003f800000;
		this.dim = 0.6;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_EmissionColor");
		*(int *)&SunsetCourt_ChaseLights_TypeInfo.interfaceOffsets.interfaceType = iVar1;
		return;
	}
}

