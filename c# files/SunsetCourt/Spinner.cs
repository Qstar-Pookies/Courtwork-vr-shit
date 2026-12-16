// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class Spinner : MonoBehaviour // TypeDefIndex: 2623
{
	// Fields
	public Vector3 axis; // 0x20
	public float degreesPerSecond; // 0x2C
	public Transform[] keepUpright; // 0x30
	private Quaternion[] rot0; // 0x38

	// Methods

	private void Start()
	{
		uint uVar1;
		UnityEngine_Quaternion_array *pUVar2;
		UnityEngine_Transform_array *pUVar3;
		UnityEngine_Quaternion_array **ppUVar4;
		long lVar5;
		long lVar6;
		UnityEngine_Quaternion_o UVar7;

		if (this.keepUpright == null) {
			return;
		}
		pUVar2 =  func_0x02614ff8(UnityEngine_Quaternion_.TypeInfo,(int)this.keepUpright.Length);
		ppUVar4 = &this.rot0;
		*ppUVar4 = pUVar2;
		func_0x02614f88(ppUVar4,pUVar2);
		pUVar3 = this.keepUpright;
		if (pUVar3 != null) {
			lVar5 = 0;
			lVar6 = 0;
			do {
				uVar1 = (uint)pUVar3.Length;
				if ((int)uVar1 <= (int)(uint)lVar5) {
					return;
				}
				if (uVar1 <= (uint)lVar5) {
		LAB_0294bb74:
					ThrowIndexOutOfRangeException();
				}
				if (pUVar3[lVar5] == null) break;
				pUVar2 = *ppUVar4;
				UVar7 = UnityEngine_Transform.get_rotation(pUVar3[lVar5]);
				if (pUVar2 == null) break;
				lVar5 = lVar5 + 1;
				if ((uint)pUVar2.Length <= (int)lVar5 - 1U) goto LAB_0294bb74;
				*(float *)((long)&pUVar2[0].x + lVar6) = UVar7.x;
				*(float *)((long)&pUVar2[0].y + lVar6) = UVar7.y;
				*(float *)((long)&pUVar2[0].z + lVar6) = UVar7.z;
				*(float *)((long)&pUVar2[0].w + lVar6) = UVar7.w;
				pUVar3 = this.keepUpright;
				lVar6 = lVar6 + 0x10;
			} while (pUVar3 != null);
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		uint uVar1;
		UnityEngine_Vector3_o axis;
		bool bVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_array *pUVar5;
		UnityEngine_Quaternion_array *pUVar6;
		long lVar7;
		long lVar8;
		ulong uVar9;
		float fVar10;
		float fVar11;

		pUVar4 = UnityEngine_Component.get_transform(this);
		axis = this.axis;
		fVar11 = this.degreesPerSecond;
		fVar10 = UnityEngine_Time.get_deltaTime();
		if (pUVar4 != null) {
			UnityEngine_Transform.Rotate(pUVar4,axis,fVar11 * fVar10,1);
			if (this.rot0 == null) {
				return;
			}
			pUVar5 = this.keepUpright;
			if (pUVar5 != null) {
				lVar7 = 0;
				bVar2 = false;
				lVar8 = 4;
				do {
					uVar1 = (uint)pUVar5.Length;
					uVar9 = lVar8 - 4;
					if ((long)(int)uVar1 <= (long)uVar9) {
						return;
					}
					if (uVar1 <= uVar9) goto LAB_0294bcd4;
					pUVar4 = pUVar5[lVar8 + -4];
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = UnityEngine_Object.op_Implicit(pUVar4);
					if (bVar3) {
						pUVar5 = this.keepUpright;
						if (pUVar5 == null) break;
						if ((uint)pUVar5.Length <= uVar9) {
		LAB_0294bcd4:
							ThrowIndexOutOfRangeException();
						}
						pUVar6 = this.rot0;
						if (pUVar6 == null) break;
						if ((uint)pUVar6.Length <= uVar9) goto LAB_0294bcd4;
						if (pUVar5[lVar8 + -4] == null) break;
						UnityEngine_Transform.set_rotation(pUVar5[lVar8 + -4], *((long)&pUVar6[0].x + lVar7));
					}
					pUVar5 = this.keepUpright;
					lVar8 = lVar8 + 1;
					lVar7 = lVar7 + 0x10;
				} while (pUVar5 != null);
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		undefined8 uVar1;
		float fVar2;

		uVar1 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[3].field_0xc;
		fVar2 = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].interfaceType + 4);
		this.degreesPerSecond = 5.0;
		(this.axis).x = (float)(int)uVar1;
		(this.axis).y = (float)(int)((ulong)uVar1 >> 0x20);
		(this.axis).z = fVar2;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

