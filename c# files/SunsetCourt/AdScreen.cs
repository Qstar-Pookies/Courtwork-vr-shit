// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class AdScreen : MonoBehaviour // TypeDefIndex: 1939
{
	// Fields
	public float interval; // 0x20
	public int offset; // 0x24
	private Renderer rend; // 0x28
	private MaterialPropertyBlock mpb; // 0x30
	private int shown; // 0x38
	private static readonly int St; // 0x0
	private static readonly int Col; // 0x4

	// Methods

	private void Start()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Renderer_o *pUVar3;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		uint uVar4;
		UnityEngine_Renderer_o **ppUVar5;
		UnityEngine_Object_o *x;
		double dVar6;
		double dVar7;
		float fVar8;
		UnityEngine_Bounds_o UStack_58;

		pUVar3 =  UnityEngine_Component.GetComponent<__Canon>(this, Method_UnityEngine_Component_GetComponent<Renderer>__);
		ppUVar5 = &this.rend;
		*ppUVar5 = pUVar3;
		func_0x02614f88(ppUVar5,pUVar3);
		__this_00 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		this.mpb = __this_00;
		func_0x02614f88(&this.mpb,__this_00);
		x = *ppUVar5;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar2) {
			return;
		}
		if (*ppUVar5 == null) {
		LAB_027a661c:
			ThrowNullReferenceException();
		}
		UnityEngine_Renderer.get_bounds(&UStack_58,*ppUVar5);
		fVar8 = UStack_58.m_Center.x;
		if (*ppUVar5 == null) goto LAB_027a661c;
		UnityEngine_Renderer.get_bounds(&UStack_58,*ppUVar5);
		fVar8 = fVar8 * 7.0 + UStack_58.m_Center.z * 3.0;
		dVar7 = (double)fVar8;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		dVar6 = (double)func_0x05c33aa0(dVar7,&UStack_58);
		if (0.0 <= fVar8) {
			if (dVar6 != 0.5) {
				dVar6 = (double)(long)(dVar7 + 0.5);
				goto LAB_027a65b4;
			}
			dVar7 = 1.0;
		}
		else {
			if (dVar6 != -0.5) {
				dVar6 = (double)(long)(dVar7 + -0.5);
				goto LAB_027a65b4;
			}
			dVar7 = -1.0;
		}
		dVar6 = (double)CONCAT44(UStack_58.m_Center.y,UStack_58.m_Center.x);
		if (((long)dVar6 & 1U) != 0) {
			dVar6 = dVar6 + dVar7;
		}
		LAB_027a65b4:
		uVar4 = (uint)dVar6;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		uVar1 = -uVar4;
		if (-1 < (int)uVar4) {
			uVar1 = uVar4;
		}
		uVar4 = uVar1 & 7;
		if (-1 < (int)-uVar1) {
			uVar4 = -(-uVar1 & 7);
		}
		this.offset = uVar4;
		return;
	}

	private void Update()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Renderer_o *pUVar3;
		MethodInfo *extraout_x1;
		uint uVar4;
		long lVar5;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o *pUVar6;
		longlong lVar7;
		float fVar8;
		float fVar9;
		int iVar10;
		UnityEngine_Vector4_o value;
		UnityEngine_Color_o value_00;

		x = this.rend;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return;
		}
		fVar8 = UnityEngine_Time.get_time();
		fVar9 = this.interval;
		iVar10 = this.offset;
		fVar8 = fVar8 / fVar9 + (float)iVar10;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar9 = (float)(int)fVar8;
		fVar8 = fVar8 - fVar9;
		uVar4 = (uint)fVar9;
		fVar9 = 0.04;
		uVar1 = -uVar4;
		uVar4 = uVar4 & 7;
		if (-1 < (int)uVar1) {
			uVar4 = -(uVar1 & 7);
		}
		if (fVar8 < 0.04) {
		LAB_027a6748:
			fVar9 = fVar8 / fVar9;
		}
		else {
			fVar9 = 1.0;
			if (0.97 < fVar8) {
				fVar8 = 1.0 - fVar8;
				fVar9 = 0.03;
				goto LAB_027a6748;
			}
		}
		if (this.rend != null) {
			UnityEngine_Renderer.GetPropertyBlock(this.rend,this.mpb);
			if (uVar4 == this.shown) {
				pUVar6 = this.mpb;
				if (*(int *)&SunsetCourt_AdScreen_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
			}
			else {
				this.shown = uVar4;
				pUVar6 = this.mpb;
				if (*(int *)&SunsetCourt_AdScreen_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pUVar6 == null) goto LAB_027a686c;
				iVar10 = uVar4 + ((uint)(int)(char)uVar4 >> 0xd & 3);
				value.w = (float)(iVar10 * 0x1000000 >> 0x1a) / 2.0;
				value.z = (float)(int)(char)((char)uVar4 - ((byte)iVar10 & 0xfc)) / 4.0;
				value.x = 0.25;
				value.y = 0.5;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar6,*(int *)&SunsetCourt_AdScreen_TypeInfo.interfaceOffsets.interfaceType, value);
				pUVar6 = this.mpb;
			}
			if (pUVar6 != null) {
				value_00.a = fVar9 * 0.85 + 0.15;
				value_00.r = value_00.a * 0.95;
				value_00.g = value_00.r;
				value_00.b = value_00.r;
				UnityEngine_MaterialPropertyBlock.SetColor(pUVar6,*(int *)((long)&SunsetCourt_AdScreen_TypeInfo.interfaceOffsets. interfaceType + 4),value_00);
				pUVar3 = this.rend;
				if (pUVar3 != null) {
					pUVar6 = this.mpb;
					if (pUVar3 == null) {
						ThrowNullReferenceException(0,pUVar6,0);
					}
					lVar5 = pUVar3.m_CachedPtr;
					if (lVar5 == 0) {
						FUN_05931ee8(pUVar3,0);
					}
					lVar7 = 0;
					if (pUVar6 != null) {
						lVar7 = pUVar6.m_Ptr;
					}
					if (pcRam00000000063b8c98 == (code *)0x0) {
						pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam00000000063b8c98)(lVar5,lVar7);
					return;
				}
			}
		}
		LAB_027a686c:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.interval = 6.0;
		this.shown = -1;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_BaseMap_ST");
		*(int *)&SunsetCourt_AdScreen_TypeInfo.interfaceOffsets.interfaceType = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_BaseColor");
		*(int *)((long)&SunsetCourt_AdScreen_TypeInfo.interfaceOffsets.interfaceType + 4) = iVar1;
		return;
	}
}

