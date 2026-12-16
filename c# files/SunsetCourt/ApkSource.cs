// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class ApkSource // TypeDefIndex: 2288
{
	// Fields
	public const string OfficialPackageId = "com.irlsportsstudio.courtworkvr";
	public const string Message = "Official Meta Quest Store installation required. Sideloaded or modified APKs cannot connect.";
	public const int PackageSourceUnspecified = 0;
	public const int PackageSourceOther = 1;
	public const int PackageSourceStore = 2;
	public const int PackageSourceLocalFile = 3;
	public const int PackageSourceDownloadedFile = 4;
	[CompilerGenerated]
	private static string <InstallSource>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <RejectReason>k__BackingField; // 0x8
	[CompilerGenerated]
	private static string <ApkDigest>k__BackingField; // 0x10

	// Properties
	public static string InstallSource { get; set; }
	public static string RejectReason { get; set; }
	public static string ApkDigest { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_InstallSource()
	{
		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return SunsetCourt_ApkSource_TypeInfo.interfaceOffsets.interfaceType;
	}

	[CompilerGenerated]
	private static void set_InstallSource(string value)
	{
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ApkSource_TypeInfo,method);
		}
		SunsetCourt_ApkSource_TypeInfo.interfaceOffsets.interfaceType = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_ApkSource_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_ApkSource_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public static string get_RejectReason()
	{
		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return *(System_String_o **)&SunsetCourt_ApkSource_TypeInfo.interfaceOffsets.offset;
	}

	[CompilerGenerated]
	private static void set_RejectReason(string value)
	{
		int *piVar1;
		SunsetCourt_ApkSource_c *pSVar2;
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ApkSource_TypeInfo,method);
		}
		pSVar2 = SunsetCourt_ApkSource_TypeInfo;
		*(System_String_o **)&SunsetCourt_ApkSource_TypeInfo.interfaceOffsets.offset = value;
		piVar1 = &pSVar2.interfaceOffsets.offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public static string get_ApkDigest()
	{
		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return SunsetCourt_ApkSource_TypeInfo.interfaceOffsets[1].interfaceType;
	}

	[CompilerGenerated]
	private static void set_ApkDigest(string value)
	{
		SunsetCourt_ApkSource_c *pSVar1;
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ApkSource_TypeInfo,method);
		}
		pSVar1 = SunsetCourt_ApkSource_TypeInfo;
		SunsetCourt_ApkSource_TypeInfo.interfaceOffsets[1].interfaceType = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 1) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 1) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		System_String_o *pSVar1;

		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = "";
		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_ApkSource_TypeInfo.interfaceOffsets.interfaceType = pSVar1;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_ApkSource_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_ApkSource_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public static string ComputeApkDigest(string apkPath)
	{
		long lVar1;
		uint uVar2;
		SunsetCourt_ApkSource_c *pSVar3;
		bool bVar4;
		System_String_o *pSVar5;
		long lVar6;
		System_Text_StringBuilder_o *pSVar7;
		System_IO_Stream_o *stream;
		System_IO_Compression_ZipArchive_o *this;
		System_IO_Compression_ZipArchiveEntry_o *__this_00;
		System_Text_StringBuilder_o *pSVar8;
		longlong lVar9;
		undefined8 *puVar10;
		byte *pbVar11;
		System_Security_Cryptography_SHA256_o *__this_01;
		System_Text_Encoding_o *pSVar12;
		undefined8 uVar13;
		System_Byte_array *pSVar14;
		Il2CppClass *pIVar15;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		ulong uVar16;
		System_IO_Stream_c *pSVar17;
		int *piVar18;
		ulong uVar19;

		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ApkSource_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ApkSource_TypeInfo,method);
		}
		bVar4 = System_String.IsNullOrEmpty( SunsetCourt_ApkSource_TypeInfo.interfaceOffsets[1].interfaceType);
		if (bVar4) {
			bVar4 = System_String.IsNullOrEmpty(apkPath);
			if (bVar4) {
				if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar5 = UnityEngine_Application.get_dataPath();
				apkPath = "";
				if (pSVar5 != null) {
					apkPath = pSVar5;
				}
			}
			bVar4 = System_String.IsNullOrEmpty(apkPath);
			if (bVar4) {
				return "";
			}
			bVar4 = System_IO_File.Exists(apkPath);
			if (!bVar4) {
				return "";
			}
			lVar6 = func_0x02614ff8(string___TypeInfo,9);
			*(System_String_o **)(lVar6 + 0x20) = "AndroidManifest.xml";
			func_0x02614f88();
			*(System_String_o **)(lVar6 + 0x28) = "classes.dex";
			func_0x02614f88();
			*(System_String_o **)(lVar6 + 0x30) = "classes2.dex";
			func_0x02614f88();
			*(System_String_o **)(lVar6 + 0x38) = "classes3.dex";
			func_0x02614f88();
			*(System_String_o **)(lVar6 + 0x40) = "lib/arm64-v8a/libil2cpp.so";
			func_0x02614f88();
			*(System_String_o **)(lVar6 + 0x48) = "lib/arm64-v8a/libunity.so";
			func_0x02614f88();
			*(System_String_o **)(lVar6 + 0x50) = "lib/arm64-v8a/libmain.so";
			func_0x02614f88();
			*(System_String_o **)(lVar6 + 0x58) = "lib/arm64-v8a/libgame.so";
			func_0x02614f88();
			*(System_String_o **)(lVar6 + 0x60) = "assets/bin/Data/Managed/Metadata/global-metadata.dat";
			func_0x02614f88();
			pSVar7 = func_0x02615454(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar7,0x100);
			System_Text_StringBuilder.Append(pSVar7,"cw-apk-v1:");
			stream = func_0x02615454(System_IO_FileStream_TypeInfo);
			System_IO_FileStream.ctor(stream,apkPath,3,1,1);
			this =  func_0x02615454(System_IO_Compression_ZipArchive_TypeInfo);
			System_IO_Compression_ZipArchive.ctor(this,stream,0,false);
			if (0 < (int)*(ulong *)(lVar6 + 0x18)) {
				uVar19 = 0;
				uVar16 = *(ulong *)(lVar6 + 0x18) & 0xffffffff;
				lVar1 = lVar6 + 0x20;
				do {
					__this_00 = System_IO_Compression_ZipArchive.GetEntry(this,*(System_String_o **)(lVar1 + uVar19 * 8));
					bVar4 = *(uint *)(lVar6 + 0x18) <= uVar19;
					if (__this_00 == null) {
						pSVar8 = System_Text_StringBuilder.Append(pSVar7,*(System_String_o **)(lVar1 + uVar19 * 8));
						System_Text_StringBuilder.Append(pSVar8,"=missing;");
					}
					else {
						pSVar8 = System_Text_StringBuilder.Append(pSVar7,*(System_String_o **)(lVar1 + uVar19 * 8));
						pSVar8 = System_Text_StringBuilder.Append(pSVar8,0x3d);
						lVar9 = System_IO_Compression_ZipArchiveEntry.get_Length(__this_00);
						pSVar8 = System_Text_StringBuilder.Append(pSVar8,lVar9);
						pSVar8 = System_Text_StringBuilder.Append(pSVar8,0x3a);
						lVar9 = System_IO_Compression_ZipArchiveEntry.get_CompressedLength(__this_00);
						pSVar8 = System_Text_StringBuilder.Append(pSVar8,lVar9);
						System_Text_StringBuilder.Append(pSVar8,0x3b);
					}
					uVar16 = (ulong)*(uint *)(lVar6 + 0x18);
					uVar19 = uVar19 + 1;
				} while ((long)uVar19 < (long)(int)*(uint *)(lVar6 + 0x18));
			}
			if (this != null) {
				lVar6 = *(long *)this;
				uVar19 = (ulong)*(ushort *)(lVar6 + 0x126);
				if (uVar19 != 0) {
					piVar18 = (int *)(*(long *)(lVar6 + 0x90) + 8);
					do {
						if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
							puVar10 = (undefined8 *)(lVar6 + (long)*piVar18 * 0x10 + 0x130);
							goto LAB_0281e02c;
						}
						uVar19 = uVar19 - 1;
						piVar18 = piVar18 + 4;
					} while (uVar19 != 0);
				}
				puVar10 = (undefined8 *)func_0x0265150c(this,System_IDisposable_TypeInfo,0);
		LAB_0281e02c:
				(*(code *)*puVar10)(this,puVar10[1]);
			}
			if (stream != null) {
				pSVar17 = stream.klass;
				uVar19 = (ulong)*(ushort *)&pSVar17.field_0x126;
				if (uVar19 != 0) {
					piVar18 = (int *)(*(long *)&pSVar17.field_0x90 + 8);
					do {
						if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
							pbVar11 = &pSVar17.typeHierarchyDepth + (long)*piVar18 * 0x10;
							goto LAB_0281e0b8;
						}
						uVar19 = uVar19 - 1;
						piVar18 = piVar18 + 4;
					} while (uVar19 != 0);
				}
				pbVar11 = (byte *)func_0x0265150c(stream,System_IDisposable_TypeInfo,0);
		LAB_0281e0b8:
				(**(code **)pbVar11)(stream,(((System_IO_Stream_VTable *)(pbVar11 + 8))._0_Equals).methodPtr);
			}
			__this_01 = System_Security_Cryptography_SHA256.Create();
			pSVar12 = System_Text_Encoding.get_UTF8();
			uVar13 = (*(code *)(pSVar7.klass.vtable)._2_GetHashCode.method) (pSVar7,(pSVar7.klass.vtable)._3_ToString.methodPtr);
			if (pSVar12 == null) {
				ThrowNullReferenceException(uVar13,uVar13);
			}
			pSVar14 =  (**(code **)(*(long *)pSVar12 + 0x270)) (pSVar12,uVar13,*(undefined8 *)(*(long *)pSVar12 + 0x278));
			pSVar14 = System_Security_Cryptography_HashAlgorithm.ComputeHash(__this_01,pSVar14);
			pSVar7 = func_0x02615454(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar7,0x40);
			if (0 < (int)pSVar14.Length) {
				uVar19 = 0;
				uVar16 = pSVar14.Length & 0xffffffff;
				do {
					pSVar5 = System_Byte.ToString((char)pSVar14 + ' ' + (char)uVar19,"x2");
					System_Text_StringBuilder.Append(pSVar7,pSVar5);
					uVar2 = (uint)pSVar14.Length;
					uVar16 = (ulong)uVar2;
					uVar19 = uVar19 + 1;
				} while ((long)uVar19 < (long)(int)uVar2);
			}
			pIVar15 =  (*(code *)(pSVar7.klass.vtable)._2_GetHashCode.method) (pSVar7,(pSVar7.klass.vtable)._3_ToString.methodPtr);
			if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar3 = SunsetCourt_ApkSource_TypeInfo;
			SunsetCourt_ApkSource_TypeInfo.interfaceOffsets[1].interfaceType = pIVar15;
			func_0x02614f88(pSVar3.interfaceOffsets + 1,pIVar15);
			if (__this_01 != null) {
				lVar6 = *(long *)__this_01;
				uVar19 = (ulong)*(ushort *)(lVar6 + 0x126);
				if (uVar19 != 0) {
					piVar18 = (int *)(*(long *)(lVar6 + 0x90) + 8);
					do {
						if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
							puVar10 = (undefined8 *)(lVar6 + (long)*piVar18 * 0x10 + 0x130);
							goto LAB_0281e288;
						}
						uVar19 = uVar19 - 1;
						piVar18 = piVar18 + 4;
					} while (uVar19 != 0);
				}
				puVar10 = (undefined8 *)func_0x0265150c(__this_01,System_IDisposable_TypeInfo,0);
		LAB_0281e288:
				(*(code *)*puVar10)(__this_01,puVar10[1]);
			}
		}
		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return SunsetCourt_ApkSource_TypeInfo.interfaceOffsets[1].interfaceType;
	}

	public static bool EvaluateInstallSource(string pkg, string dataPath, string sourceDir, bool debuggable, string installer, string initiating, string originating, int source, out string installTag, out string rejectReason)
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		System_String_o **ppSVar5;
		int iStack_64;

		iStack_64 = source;
		pSVar2 = "";
		if (pkg != null) {
			pSVar2 = pkg;
		}
		bVar1 = System_String.Equals(pSVar2,"com.irlsportsstudio.courtworkvr",4);
		if (bVar1) {
			pSVar2 = "";
			if (dataPath != null) {
				pSVar2 = dataPath;
			}
			bVar1 = System_String.IsNullOrEmpty(pSVar2);
			if (bVar1) {
		LAB_0281e898:
				pSVar3 = "";
				if (sourceDir != null) {
					pSVar3 = sourceDir;
				}
				bVar1 = System_String.IsNullOrEmpty(pSVar3);
				pMVar4 = extraout_x1;
				if (!bVar1) {
					if (pSVar3 == null) goto LAB_0281ed08;
					bVar1 = System_String.StartsWith(pSVar3,"/data/app/",4);
					if ((!bVar1) || (bVar1 = System_String.Contains(pSVar3,"com.irlsportsstudio.courtworkvr"), !bVar1)) {
						*installTag = "sideload:sourcedir";
						func_0x02614f88(installTag);
						ppSVar5 = &"apk:sourcedir";
						goto LAB_0281ea50;
					}
					bVar1 = System_String.IsNullOrEmpty(pSVar2);
					pMVar4 = extraout_x1_00;
					if (!bVar1) {
						if (pSVar2 == null) goto LAB_0281ed08;
						bVar1 = System_String.EndsWith(pSVar2,".apk",5);
						pMVar4 = extraout_x1_01;
						if ((bVar1) && (bVar1 = System_String.Equals(pSVar2,pSVar3,4), pMVar4 = extraout_x1_02, !bVar1)) {
							*installTag = "sideload:path-mismatch";
							func_0x02614f88(installTag);
							ppSVar5 = &"apk:path-mismatch";
							goto LAB_0281ea50;
						}
					}
				}
				if (debuggable) {
					*installTag = "sideload:debuggable";
					func_0x02614f88(installTag);
					ppSVar5 = &"apk:debuggable";
				}
				else {
					if (1 < source - 3U) {
						if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
							pMVar4 = extraout_x1_03;
						}
						bVar1 = SunsetCourt_ApkSource.FileInstaller(installer,pMVar4);
						pMVar4 = method_00;
						if (((bVar1) || (bVar1 = SunsetCourt_ApkSource.FileInstaller(initiating,method_00), pMVar4 = method_01, bVar1)) || (bVar1 = SunsetCourt_ApkSource.FileInstaller(originating,method_01), pMVar4 = method_02, bVar1)) {
							bVar1 = SunsetCourt_ApkSource.FileInstaller(installer,pMVar4);
							if ((!bVar1) && (bVar1 = SunsetCourt_ApkSource.FileInstaller(initiating,method_03), installer = initiating, !bVar1)) {
								installer = originating;
							}
							pSVar2 = "sideload:";
							if (installer == null) {
								if ("unknown" == null) {
		LAB_0281ed08:
									ThrowNullReferenceException();
								}
								pSVar3 = System_String.ToLowerInvariant("unknown");
								pSVar2 = System_String.Concat(pSVar2,pSVar3);
								*installTag = pSVar2;
								func_0x02614f88(installTag,pSVar2);
								installer = "sideload";
								if ("sideload" == null) goto LAB_0281ed08;
							}
							else {
								pSVar3 = System_String.ToLowerInvariant(installer);
								pSVar2 = System_String.Concat(pSVar2,pSVar3);
								*installTag = pSVar2;
								func_0x02614f88(installTag,pSVar2);
							}
							pSVar2 = "apk:";
							pSVar3 = System_String.ToLowerInvariant(installer);
						}
						else {
							bVar1 = SunsetCourt_ApkSource.Official(installer,method_02);
							if (((bVar1) || (bVar1 = SunsetCourt_ApkSource.Official(initiating,method_04), bVar1)) || ((source == 2 && ((bVar1 = System_String.IsNullOrEmpty(installer), bVar1 && (bVar1 = System_String.IsNullOrEmpty(initiating), bVar1))))))
							{
								bVar1 = System_String.IsNullOrEmpty(installer);
								if ((!bVar1) || (bVar1 = System_String.IsNullOrEmpty(initiating), pSVar2 = "src2", installer = initiating, !bVar1)) {
									if (installer == null) goto LAB_0281ed08;
									pSVar2 = System_String.ToLowerInvariant(installer);
								}
								pSVar2 = System_String.Concat("store:",pSVar2);
								*installTag = pSVar2;
								func_0x02614f88(installTag,pSVar2);
								*rejectReason = "";
								func_0x02614f88(rejectReason);
								return false;
							}
							bVar1 = System_String.IsNullOrEmpty(installer);
							if ((bVar1) && (bVar1 = System_String.IsNullOrEmpty(initiating), installer = "unknown-source", !bVar1)) {
								installer = initiating;
							}
							if (installer == null) goto LAB_0281ed08;
							pSVar2 = System_String.ToLowerInvariant(installer);
							pSVar2 = System_String.Concat("sideload:",pSVar2);
							*installTag = pSVar2;
							func_0x02614f88(installTag,pSVar2);
							pSVar3 = System_String.ToLowerInvariant(installer);
							pSVar2 = "apk:";
						}
						pSVar2 = System_String.Concat(pSVar2,pSVar3);
						*rejectReason = pSVar2;
						goto LAB_0281ea58;
					}
					pSVar2 = System_Int32.ToString((int)&iStack_64);
					pSVar2 = System_String.Concat("file:src",pSVar2);
					*installTag = pSVar2;
					func_0x02614f88(installTag,pSVar2);
					ppSVar5 = &"apk:file";
				}
			}
			else {
				if (pSVar2 == null) goto LAB_0281ed08;
				bVar1 = System_String.EndsWith(pSVar2,".apk",5);
				if ((!bVar1) || ((bVar1 = System_String.StartsWith(pSVar2,"/data/app/",4), bVar1 && (bVar1 = System_String.Contains(pSVar2,"com.irlsportsstudio.courtworkvr"), bVar1)))) goto LAB_0281e898;
				*installTag = "sideload:path";
				func_0x02614f88(installTag);
				ppSVar5 = &"apk:path";
			}
		LAB_0281ea50:
			pSVar2 = *ppSVar5;
		}
		else {
			pSVar2 = System_String.Concat("bad-pkg:",pkg);
			*installTag = pSVar2;
			func_0x02614f88(installTag,pSVar2);
			pSVar2 = "bad-pkg";
		}
		*rejectReason = pSVar2;
		LAB_0281ea58:
		func_0x02614f88(rejectReason,pSVar2);
		return true;
	}

	public static bool IsRandomFile()
	{
		System_String_o *dataPath;
		SunsetCourt_ApkSource_c *pSVar1;
		bool bVar2;
		uint uVar3;
		uint uVar4;
		int source;
		System_String_o *pSVar5;
		UnityEngine_AndroidJavaClass_o *pUVar6;
		System___Canon_o *pSVar7;
		long lVar8;
		System_String_o *pSVar9;
		System_String_o *pSVar10;
		Il2CppClass *pIVar11;
		byte *pbVar12;
		System_Object_array *pSVar13;
		System_String_o *pSVar14;
		undefined8 uVar15;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar16;
		long *plVar17;
		System___Canon_c *pSVar18;
		UnityEngine_AndroidJavaClass_c *pUVar19;
		ulong uVar20;
		int *piVar21;
		System_String_o *pSVar22;
		System_String_o *originating;
		MethodInfo *in_stack_fffffffffffffea0;
		System_String_o *pSStack_90;
		Il2CppClass *pIStack_88;
		UnityEngine_AndroidJavaClass_o *pUStack_80;
		System___Canon_o *pSStack_78;
		System___Canon_o *pSStack_70;
		UnityEngine_AndroidJavaClass_o *pUStack_68;

		pSStack_70 = 0x0;
		pUStack_68 = 0x0;
		pUStack_80 = 0x0;
		pSStack_78 = 0x0;
		pSStack_90 = 0x0;
		pIStack_88 = 0x0;
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Debug.get_isDebugBuild();
		if (bVar2) {
			if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar10 = "dev";
			if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_ApkSource_TypeInfo.interfaceOffsets.interfaceType = pSVar10;
			func_0x02614f88(SunsetCourt_ApkSource_TypeInfo.interfaceOffsets,pSVar10);
			pSVar10 = "";
			if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar1 = SunsetCourt_ApkSource_TypeInfo;
			*(System_String_o **)&SunsetCourt_ApkSource_TypeInfo.interfaceOffsets.offset = pSVar10;
			func_0x02614f88(&pSVar1.interfaceOffsets.offset,pSVar10);
			return false;
		}
		if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar5 = UnityEngine_Application.get_identifier();
		pSVar10 = "";
		if (pSVar5 != null) {
			pSVar10 = pSVar5;
		}
		bVar2 = System_String.Equals(pSVar10,"com.irlsportsstudio.courtworkvr",4);
		if (!bVar2) {
			pSVar10 = UnityEngine_Application.get_identifier();
			pIVar11 = System_String.Concat("bad-pkg:",pSVar10);
			if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_ApkSource_TypeInfo.interfaceOffsets.interfaceType = pIVar11;
			func_0x02614f88(SunsetCourt_ApkSource_TypeInfo.interfaceOffsets,pIVar11);
			pSVar10 = "bad-pkg";
			if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar1 = SunsetCourt_ApkSource_TypeInfo;
			*(System_String_o **)&SunsetCourt_ApkSource_TypeInfo.interfaceOffsets.offset = pSVar10;
			func_0x02614f88(&pSVar1.interfaceOffsets.offset,pSVar10);
			return true;
		}
		pUVar6 = func_0x02615454(UnityEngine_AndroidJavaClass_TypeInfo);
		UnityEngine_AndroidJavaClass.ctor(pUVar6,"com.unity3d.player.UnityPlayer");
		pUStack_68 = pUVar6;
		pSVar7 = UnityEngine_AndroidJavaObject.GetStatic<__Canon>(pUVar6,"currentActivity",  Method_UnityEngine_AndroidJavaObject_GetStatic<AndroidJavaObject>__);
		pMVar16 = Method_System_Array_Empty<object>__;
		plVar17 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
		pSStack_70 = pSVar7;
		if (plVar17 == (long *)0x0) {
			func_0x02650e78(Method_System_Array_Empty<object>__);
			plVar17 = *(long **)(pMVar16 + 0x38);
		}
		lVar8 = *plVar17;
		if (*(int *)(lVar8 + 0xdc) == 0) {
			func_0x02615088();
			lVar8 = **(long **)(pMVar16 + 0x38);
		}
		pSStack_78 = UnityEngine_AndroidJavaObject.Call<__Canon>(pSVar7,"getPackageManager", **(undefined8 **)(lVar8 + 0x98),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
		pUVar6 = func_0x02615454(UnityEngine_AndroidJavaClass_TypeInfo);
		UnityEngine_AndroidJavaClass.ctor(pUVar6,"android.os.Build$VERSION");
		pSVar7 = pSStack_70;
		pMVar16 = Method_System_Array_Empty<object>__;
		plVar17 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
		pUStack_80 = pUVar6;
		if (plVar17 == (long *)0x0) {
			func_0x02650e78(Method_System_Array_Empty<object>__);
			plVar17 = *(long **)(pMVar16 + 0x38);
		}
		lVar8 = *plVar17;
		if (*(int *)(lVar8 + 0xdc) == 0) {
			func_0x02615088();
			lVar8 = **(long **)(pMVar16 + 0x38);
		}
		pSVar9 =  UnityEngine_AndroidJavaObject.Call<__Canon>(pSVar7,"getPackageName", **(undefined8 **)(lVar8 + 0x98), Method_UnityEngine_AndroidJavaObject_Call<string>__);
		pSVar7 = pSStack_70;
		pSVar5 = "";
		pMVar16 = Method_System_Array_Empty<object>__;
		plVar17 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
		pSVar10 = "";
		if (pSVar9 != null) {
			pSVar10 = pSVar9;
		}
		if (plVar17 == (long *)0x0) {
			func_0x02650e78(Method_System_Array_Empty<object>__);
			plVar17 = *(long **)(pMVar16 + 0x38);
		}
		lVar8 = *plVar17;
		if (*(int *)(lVar8 + 0xdc) == 0) {
			func_0x02615088();
			lVar8 = **(long **)(pMVar16 + 0x38);
		}
		pSVar7 = UnityEngine_AndroidJavaObject.Call<__Canon>(pSVar7,"getApplicationInfo", **(undefined8 **)(lVar8 + 0x98),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
		if (pSVar7 == null) {
			uVar3 = 0;
		}
		else {
			uVar3 = UnityEngine_AndroidJavaObject.Get<int>(pSVar7,"flags", Method_UnityEngine_AndroidJavaObject_Get<int>__);
			uVar3 = uVar3 >> 1 & 1;
			pSVar9 =  UnityEngine_AndroidJavaObject.Get<__Canon>(pSVar7,"sourceDir", Method_UnityEngine_AndroidJavaObject_Get<string>__);
			pSVar5 = "";
			if (pSVar9 != null) {
				pSVar5 = pSVar9;
			}
		}
		if (pSVar7 != null) {
			pSVar18 = pSVar7.klass;
			uVar20 = (ulong)*(ushort *)&pSVar18.field_0x126;
			if (uVar20 != 0) {
				piVar21 = (int *)(*(long *)&pSVar18.field_0x90 + 8);
				do {
					if (*(System_IDisposable_c **)(piVar21 + -2) == System_IDisposable_TypeInfo) {
						pbVar12 = &pSVar18.typeHierarchyDepth + (long)*piVar21 * 0x10;
						goto LAB_0281f7c4;
					}
					uVar20 = uVar20 - 1;
					piVar21 = piVar21 + 4;
				} while (uVar20 != 0);
			}
			pbVar12 = (byte *)func_0x0265150c(pSVar7,System_IDisposable_TypeInfo,0);
		LAB_0281f7c4:
			(**(code **)pbVar12)(pSVar7,(((System___Canon_VTable *)(pbVar12 + 8))._0_Equals).methodPtr);
		}
		bVar2 = System_String.IsNullOrEmpty(pSVar5);
		pMVar16 = extraout_x1;
		pSVar9 = pSVar5;
		if (bVar2) {
			pSVar9 = UnityEngine_Application.get_dataPath();
			pMVar16 = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pMVar16 = extraout_x1_01;
		}
		SunsetCourt_ApkSource.ComputeApkDigest(pSVar9,pMVar16);
		uVar4 = UnityEngine_AndroidJavaObject.GetStatic<int>(pUStack_80,"SDK_INT", Method_UnityEngine_AndroidJavaObject_GetStatic<int>__);
		pSVar7 = pSStack_78;
		pSVar13 = func_0x02614ff8(object___TypeInfo,1);
		if (pSVar13 == null) {
		LAB_0281fff0:
			ThrowNullReferenceException();
		}
		pSVar13[0] = pSVar10;
		func_0x02614f88(pSVar13.m_Items,pSVar10);
		if (pSVar7 == null) goto LAB_0281fff0;
		pSVar9 =  UnityEngine_AndroidJavaObject.Call<__Canon>(pSVar7,"getInstallerPackageName",pSVar13, Method_UnityEngine_AndroidJavaObject_Call<string>__);
		bVar2 = System_String.IsNullOrEmpty(pSVar9);
		if (bVar2) {
			pSVar9 = UnityEngine_Application.get_installerName();
		}
		pSVar7 = pSStack_78;
		if ((int)uVar4 < 0x1e) {
			pSVar22 = 0x0;
			originating = 0x0;
			source = -1;
			goto LAB_0281fbb0;
		}
		pSVar13 = func_0x02614ff8(object___TypeInfo,1);
		if (pSVar13 == null) {
		LAB_02820034:
			ThrowNullReferenceException();
		}
		pSVar13[0] = pSVar10;
		func_0x02614f88(pSVar13.m_Items,pSVar10);
		if (pSVar7 == null) goto LAB_02820034;
		pSVar7 = UnityEngine_AndroidJavaObject.Call<__Canon>(pSVar7,"getInstallSourceInfo",pSVar13,  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
		pMVar16 = Method_System_Array_Empty<object>__;
		if (pSVar7 == null) {
			originating = 0x0;
			pSVar22 = 0x0;
		LAB_0281fb20:
			source = -1;
		}
		else {
			plVar17 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
			if (plVar17 == (long *)0x0) {
				func_0x02650e78(Method_System_Array_Empty<object>__);
				plVar17 = *(long **)(pMVar16 + 0x38);
			}
			lVar8 = *plVar17;
			if (*(int *)(lVar8 + 0xdc) == 0) {
				func_0x02615088();
				lVar8 = **(long **)(pMVar16 + 0x38);
			}
			pSVar22 =  UnityEngine_AndroidJavaObject.Call<__Canon>(pSVar7,"getInstallingPackageName", **(undefined8 **)(lVar8 + 0x98), Method_UnityEngine_AndroidJavaObject_Call<string>__);
			bVar2 = System_String.IsNullOrEmpty(pSVar22);
			pMVar16 = Method_System_Array_Empty<object>__;
			if (!bVar2) {
				pSVar9 = pSVar22;
			}
			plVar17 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
			if (plVar17 == (long *)0x0) {
				func_0x02650e78(Method_System_Array_Empty<object>__);
				plVar17 = *(long **)(pMVar16 + 0x38);
			}
			lVar8 = *plVar17;
			if (*(int *)(lVar8 + 0xdc) == 0) {
				func_0x02615088();
				lVar8 = **(long **)(pMVar16 + 0x38);
			}
			pSVar22 =  UnityEngine_AndroidJavaObject.Call<__Canon>(pSVar7,"getInitiatingPackageName", **(undefined8 **)(lVar8 + 0x98), Method_UnityEngine_AndroidJavaObject_Call<string>__);
			pMVar16 = Method_System_Array_Empty<object>__;
			plVar17 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
			if (plVar17 == (long *)0x0) {
				func_0x02650e78(Method_System_Array_Empty<object>__);
				plVar17 = *(long **)(pMVar16 + 0x38);
			}
			lVar8 = *plVar17;
			if (*(int *)(lVar8 + 0xdc) == 0) {
				func_0x02615088();
				lVar8 = **(long **)(pMVar16 + 0x38);
			}
			originating =  UnityEngine_AndroidJavaObject.Call<__Canon>(pSVar7,"getOriginatingPackageName", **(undefined8 **)(lVar8 + 0x98),  Method_UnityEngine_AndroidJavaObject_Call<string>__);
			pMVar16 = Method_System_Array_Empty<object>__;
			if (uVar4 < 0x21) goto LAB_0281fb20;
			plVar17 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
			if (plVar17 == (long *)0x0) {
				func_0x02650e78(Method_System_Array_Empty<object>__);
				plVar17 = *(long **)(pMVar16 + 0x38);
			}
			lVar8 = *plVar17;
			if (*(int *)(lVar8 + 0xdc) == 0) {
				func_0x02615088();
				lVar8 = **(long **)(pMVar16 + 0x38);
			}
			source = UnityEngine_AndroidJavaObject.Call<int>(pSVar7,"getPackageSource", **(undefined8 **)(lVar8 + 0x98), Method_UnityEngine_AndroidJavaObject_Call<int>__);
		}
		if (pSVar7 != null) {
			pSVar18 = pSVar7.klass;
			uVar20 = (ulong)*(ushort *)&pSVar18.field_0x126;
			if (uVar20 != 0) {
				piVar21 = (int *)(*(long *)&pSVar18.field_0x90 + 8);
				do {
					if (*(System_IDisposable_c **)(piVar21 + -2) == System_IDisposable_TypeInfo) {
						pbVar12 = &pSVar18.typeHierarchyDepth + (long)*piVar21 * 0x10;
						goto LAB_0281fb88;
					}
					uVar20 = uVar20 - 1;
					piVar21 = piVar21 + 4;
				} while (uVar20 != 0);
			}
			pbVar12 = (byte *)func_0x0265150c(pSVar7,System_IDisposable_TypeInfo,0);
		LAB_0281fb88:
			(**(code **)pbVar12)(pSVar7,(((System___Canon_VTable *)(pbVar12 + 8))._0_Equals).methodPtr);
		}
		LAB_0281fbb0:
		pSVar14 = UnityEngine_Application.get_dataPath();
		dataPath = "";
		if (pSVar14 != null) {
			dataPath = pSVar14;
		}
		bVar2 = SunsetCourt_ApkSource.EvaluateInstallSource(pSVar10,dataPath,pSVar5,uVar3 != 0,pSVar9,pSVar22,originating,source, (System_String_o **)&pIStack_88,&pSStack_90,in_stack_fffffffffffffea0);
		pIVar11 = pIStack_88;
		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_ApkSource_TypeInfo.interfaceOffsets.interfaceType = pIVar11;
		func_0x02614f88(SunsetCourt_ApkSource_TypeInfo.interfaceOffsets,pIVar11);
		pSVar10 = pSStack_90;
		if (*(int *)&SunsetCourt_ApkSource_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = SunsetCourt_ApkSource_TypeInfo;
		*(System_String_o **)&SunsetCourt_ApkSource_TypeInfo.interfaceOffsets.offset = pSVar10;
		func_0x02614f88(&pSVar1.interfaceOffsets.offset,pSVar10);
		pUVar6 = pUStack_80;
		if (pUStack_80 != null) {
			pUVar19 = pUStack_80.klass;
			uVar20 = (ulong)*(ushort *)&pUVar19.field_0x126;
			if (uVar20 != 0) {
				piVar21 = (int *)(*(long *)&pUVar19.field_0x90 + 8);
				do {
					if (*(System_IDisposable_c **)(piVar21 + -2) == System_IDisposable_TypeInfo) {
						pbVar12 = &pUVar19.typeHierarchyDepth + (long)*piVar21 * 0x10;
						goto LAB_0281fcfc;
					}
					uVar20 = uVar20 - 1;
					piVar21 = piVar21 + 4;
				} while (uVar20 != 0);
			}
			pbVar12 = (byte *)func_0x0265150c(pUStack_80,System_IDisposable_TypeInfo,0);
		LAB_0281fcfc:
			(**(code **)pbVar12) (pUVar6,(((UnityEngine_AndroidJavaClass_VTable *)(pbVar12 + 8))._0_Equals).methodPtr);
		}
		pSVar7 = pSStack_78;
		if (pSStack_78 != null) {
			pSVar18 = pSStack_78.klass;
			uVar20 = (ulong)*(ushort *)&pSVar18.field_0x126;
			if (uVar20 != 0) {
				piVar21 = (int *)(*(long *)&pSVar18.field_0x90 + 8);
				do {
					if (*(System_IDisposable_c **)(piVar21 + -2) == System_IDisposable_TypeInfo) {
						pbVar12 = &pSVar18.typeHierarchyDepth + (long)*piVar21 * 0x10;
						goto LAB_0281fd78;
					}
					uVar20 = uVar20 - 1;
					piVar21 = piVar21 + 4;
				} while (uVar20 != 0);
			}
			pbVar12 = (byte *)func_0x0265150c(pSStack_78,System_IDisposable_TypeInfo,0);
		LAB_0281fd78:
			(**(code **)pbVar12)(pSVar7,(((System___Canon_VTable *)(pbVar12 + 8))._0_Equals).methodPtr);
		}
		pSVar7 = pSStack_70;
		if (pSStack_70 != null) {
			pSVar18 = pSStack_70.klass;
			uVar20 = (ulong)*(ushort *)&pSVar18.field_0x126;
			if (uVar20 != 0) {
				piVar21 = (int *)(*(long *)&pSVar18.field_0x90 + 8);
				do {
					if (*(System_IDisposable_c **)(piVar21 + -2) == System_IDisposable_TypeInfo) {
						pbVar12 = &pSVar18.typeHierarchyDepth + (long)*piVar21 * 0x10;
						goto LAB_0281fdf4;
					}
					uVar20 = uVar20 - 1;
					piVar21 = piVar21 + 4;
				} while (uVar20 != 0);
			}
			pbVar12 = (byte *)func_0x0265150c(pSStack_70,System_IDisposable_TypeInfo,0);
		LAB_0281fdf4:
			(**(code **)pbVar12)(pSVar7,(((System___Canon_VTable *)(pbVar12 + 8))._0_Equals).methodPtr);
		}
		pUVar6 = pUStack_68;
		if (pUStack_68 != null) {
			pUVar19 = pUStack_68.klass;
			uVar20 = (ulong)*(ushort *)&pUVar19.field_0x126;
			if (uVar20 != 0) {
				piVar21 = (int *)(*(long *)&pUVar19.field_0x90 + 8);
				do {
					if (*(System_IDisposable_c **)(piVar21 + -2) == System_IDisposable_TypeInfo) {
						pbVar12 = &pUVar19.typeHierarchyDepth + (long)*piVar21 * 0x10;
						goto LAB_0281fe70;
					}
					uVar20 = uVar20 - 1;
					piVar21 = piVar21 + 4;
				} while (uVar20 != 0);
			}
			pbVar12 = (byte *)func_0x0265150c(pUStack_68,System_IDisposable_TypeInfo,0);
		LAB_0281fe70:
			(**(code **)pbVar12) (pUVar6,(((UnityEngine_AndroidJavaClass_VTable *)(pbVar12 + 8))._0_Equals).methodPtr);
		}
		return bVar2;
	}

	public static void ForceQuitApp()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_AndroidJavaClass_o *pUVar4;
		System___Canon_o *pSVar5;
		long lVar6;
		byte *pbVar7;
		System_Object_array *args;
		Il2CppObject *pIVar8;
		undefined8 uVar9;
		long *plVar10;
		System___Canon_c *pSVar11;
		UnityEngine_AndroidJavaClass_c *pUVar12;
		ulong uVar13;
		int *piVar14;
		System___Canon_o **ppSStack_78;
		long lStack_70;
		char cStack_68;
		UnityEngine_AndroidJavaClass_o **ppUStack_60;
		long lStack_58;
		char cStack_50;
		undefined4 uStack_40;
		UnityEngine_AndroidJavaClass_o *pUStack_38;
		System___Canon_o *pSStack_30;
		UnityEngine_AndroidJavaClass_o *pUStack_28;

		pSStack_30 = 0x0;
		pUStack_28 = 0x0;
		pUStack_38 = 0x0;
		uStack_40 = 0;
		if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Debug.get_isDebugBuild();
		if (bVar2) {
			return;
		}
		if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_Application.Quit();
		pUVar4 = func_0x02615454(UnityEngine_AndroidJavaClass_TypeInfo);
		UnityEngine_AndroidJavaClass.ctor(pUVar4,"com.unity3d.player.UnityPlayer");
		ppUStack_60 = &pUStack_28;
		lStack_58 = 0;
		cStack_50 = '\0';
		pUStack_28 = pUVar4;
		pSVar5 = UnityEngine_AndroidJavaObject.GetStatic<__Canon>(pUVar4,"currentActivity",  Method_UnityEngine_AndroidJavaObject_GetStatic<AndroidJavaObject>__);
		pMVar1 = Method_System_Array_Empty<object>__;
		ppSStack_78 = &pSStack_30;
		lStack_70 = 0;
		cStack_68 = '\0';
		pSStack_30 = pSVar5;
		if (pSVar5 != null) {
			plVar10 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
			if (plVar10 == (long *)0x0) {
				func_0x02650e78(Method_System_Array_Empty<object>__);
				plVar10 = *(long **)(pMVar1 + 0x38);
			}
			lVar6 = *plVar10;
			if (*(int *)(lVar6 + 0xdc) == 0) {
				func_0x02615088();
				lVar6 = **(long **)(pMVar1 + 0x38);
			}
			UnityEngine_AndroidJavaObject.Call(pSVar5,"finishAffinity", **(undefined8 **)(lVar6 + 0x98));
		}
		pSVar5 = *ppSStack_78;
		if (pSVar5 != null) {
			pSVar11 = pSVar5.klass;
			uVar13 = (ulong)*(ushort *)&pSVar11.field_0x126;
			if (uVar13 != 0) {
				piVar14 = (int *)(*(long *)&pSVar11.field_0x90 + 8);
				do {
					if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
						pbVar7 = &pSVar11.typeHierarchyDepth + (long)*piVar14 * 0x10;
						goto LAB_02820a88;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			pbVar7 = (byte *)func_0x0265150c(pSVar5,System_IDisposable_TypeInfo,0);
		LAB_02820a88:
			(**(code **)pbVar7)(pSVar5,(((System___Canon_VTable *)(pbVar7 + 8))._0_Equals).methodPtr);
		}
		if (lStack_70 == 0) {
			if (cStack_68 != '\0') {
				FUN_0264fc44();
			}
			pUVar4 = *ppUStack_60;
			if (pUVar4 != null) {
				pUVar12 = pUVar4.klass;
				uVar13 = (ulong)*(ushort *)&pUVar12.field_0x126;
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)&pUVar12.field_0x90 + 8);
					do {
						if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
							pbVar7 = &pUVar12.typeHierarchyDepth + (long)*piVar14 * 0x10;
							goto LAB_02820b14;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				pbVar7 = (byte *)func_0x0265150c(pUVar4,System_IDisposable_TypeInfo,0);
		LAB_02820b14:
				(**(code **)pbVar7)(pUVar4,(((UnityEngine_AndroidJavaClass_VTable *)(pbVar7 + 8))._0_Equals). methodPtr);
			}
			if (lStack_58 == 0) {
				if (cStack_50 == '\0') {
					pUVar4 =  func_0x02615454(UnityEngine_AndroidJavaClass_TypeInfo);
					UnityEngine_AndroidJavaClass.ctor(pUVar4,"android.os.Process");
					pMVar1 = Method_System_Array_Empty<object>__;
					ppUStack_60 = &pUStack_38;
					lStack_58 = 0;
					cStack_50 = '\0';
					plVar10 = *(long **)(Method_System_Array_Empty<object>__ + 0x38);
					pUStack_38 = pUVar4;
					if (plVar10 == (long *)0x0) {
						func_0x02650e78(Method_System_Array_Empty<object>__);
						plVar10 = *(long **)(pMVar1 + 0x38);
					}
					lVar6 = *plVar10;
					if (*(int *)(lVar6 + 0xdc) == 0) {
						func_0x02615088();
						lVar6 = **(long **)(pMVar1 + 0x38);
					}
					iVar3 = UnityEngine_AndroidJavaObject.CallStatic<int>(pUVar4,"myPid", **(undefined8 **)(lVar6 + 0x98),  Method_UnityEngine_AndroidJavaObject_CallStatic<int>__);
					pUVar4 = pUStack_38;
					args = func_0x02614ff8(object___TypeInfo,1);
					ppSStack_78 = (System___Canon_o **)CONCAT44(ppSStack_78._4_4_,iVar3);
					pIVar8 = func_0x02615090(int_TypeInfo,&ppSStack_78);
					if (args != null) {
						args[0] = pIVar8;
						func_0x02614f88(args.m_Items,pIVar8);
						if (pUVar4 != null) {
							UnityEngine_AndroidJavaObject.CallStatic(pUVar4,"killProcess",args);
							pUVar4 = *ppUStack_60;
							if (pUVar4 != null) {
								pUVar12 = pUVar4.klass;
								uVar13 = (ulong)*(ushort *)&pUVar12.field_0x126;
								if (uVar13 != 0) {
									piVar14 = (int *)(*(long *)&pUVar12.field_0x90 + 8);
									do {
										if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
											pbVar7 = &pUVar12.typeHierarchyDepth + (long)*piVar14 * 0x10;
											goto LAB_02820cc0;
										}
										uVar13 = uVar13 - 1;
										piVar14 = piVar14 + 4;
									} while (uVar13 != 0);
								}
								pbVar7 = (byte *)func_0x0265150c(pUVar4,System_IDisposable_TypeInfo,0);
		LAB_02820cc0:
								(**(code **)pbVar7)(pUVar4,(((UnityEngine_AndroidJavaClass_VTable *)(pbVar7 + 8)). _0_Equals).methodPtr);
							}
							if (lStack_58 == 0) {
								if (cStack_50 == '\0') {
									return;
								}
							}
							else {
								func_0x0261545c();
							}
							FUN_0264fc44();
						}
					}
					ThrowNullReferenceException();
				}
				goto LAB_02820cfc;
			}
			func_0x0261545c();
		}
		func_0x0261545c();
		LAB_02820cfc:
		FUN_0264fc44();
	}

	private static bool Official(string installer)
	{
		System_String_o *pSVar1;
		bool bVar2;
		undefined1 uVar3;
		System_String_o *a;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		bVar2 = System_String.IsNullOrEmpty(installer);
		if (bVar2) {
			bVar2 = false;
		}
		else {
			if (installer == null) {
		LAB_0281f0f0:
				ThrowNullReferenceException();
			}
			a = System_String.ToLowerInvariant(installer);
			bVar2 = System_String.op_Equality(a,"android");
			if (!bVar2) {
				if (a == null) goto LAB_0281f0f0;
				bVar2 = System_String.StartsWith(a,"com.oculus.");
				pSVar1 = "com.meta.";
				if (!bVar2) {
					if ("com.meta." == null) {
						func_0x02614fe8(&System_ArgumentNullException_TypeInfo,0,0);
						uVar5 = func_0x02615454();
						uVar6 = func_0x02614fe8(&"value");
						FUN_048761ac(uVar5,uVar6,0);
						uVar6 = func_0x02614fe8(&Method_System_String_StartsWith__);
						FUN_02615078(uVar5,uVar6);
					}
					if (pSVar1 == null) {
						func_0x02614fe8(&System_ArgumentNullException_TypeInfo);
						uVar5 = func_0x02615454();
						uVar6 = func_0x02614fe8(&"value");
						FUN_048761ac(uVar5,uVar6,0);
						uVar6 = func_0x02614fe8(&Method_System_String_StartsWith__);
						FUN_02615078(uVar5,uVar6);
					}
					if ((a == pSVar1) || (pSVar1._stringLength == 0)) {
						return true;
					}
					if (*(int *)&System_Globalization_CultureInfo_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					plVar4 = (long *)FUN_0482e8bc(0);
					if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f0))(plVar4,*(undefined8 *)(*plVar4 + 0x1f8)), plVar4 != (long *)0x0)) {
						uVar3 = (**(code **)(*plVar4 + 0x1c0))(plVar4,a,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1c8));
						return (bool)uVar3;
					}
					ThrowNullReferenceException();
				}
			}
			bVar2 = true;
		}
		return bVar2;
	}

	private static bool FileInstaller(string installer)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *this;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		long lVar8;

		bVar3 = System_String.IsNullOrEmpty(installer);
		if (bVar3) {
			return false;
		}
		bVar3 = System_String.Contains(this,"sidequest");
		if (((((bVar3) || (bVar3 = System_String.Contains(this,"packageinstaller"), bVar3)) || (bVar3 = System_String.Contains(this,"fileexplorer"), bVar3)) || (((bVar3 = System_String.Contains(this,"mobilevrstation"), bVar3 || (bVar3 = System_String.Contains(this,"zarchiver"), bVar3)) || ((bVar3 = System_String.Contains(this,"amaze"), bVar3 || ((bVar3 = System_String.Contains(this,"mtmanager"), bVar3 || (bVar3 = System_String.Contains(this,"apktool"), bVar3)))))))) || ((bVar3 = System_String.Contains(this,"luckypatcher"), bVar3 || (((((bVar3 = System_String.Contains(this,"rookie"), bVar3 || (bVar3 = System_String.Contains(this,"modloader"), bVar3)) || (bVar3 = System_String.Contains(this,"purple"), bVar3)) || ((bVar3 = System_String.Contains(this,"nyro"), bVar3 || (bVar3 = System_String.op_Equality(this,"com.android.shell"), bVar3)))) || ((bVar3 = System_String.op_Equality(this,"com.android.documentsui"), bVar3 || (bVar3 = System_String.op_Equality(this,"com.google.android.documentsui"), bVar3)))))))) {
			return true;
		}
		if (this == "com.android.vending") {
			return true;
		}
		if (this == null) {
			return false;
		}
		if ("com.android.vending" == null) {
			return false;
		}
		if (this._stringLength == "com.android.vending"._stringLength) {
			lVar8 = (long)this._stringLength << 1;
			puVar1 = &this._firstChar;
			puVar2 = &"com.android.vending"._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar8,0);
				uVar5 = FUN_048f03c8(lVar8,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar8 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar8,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar8) == *(long *)((long)puVar2 + lVar8);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	private static void .cctor()
	{
		SunsetCourt_ApkSource_TypeInfo.interfaceOffsets.interfaceType = "";
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_ApkSource_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_ApkSource_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

