#region DocumentInfomation
/*
 * Type			: Enumerator
 * File			: CodeHelpTypeEnum.cs
 * Created		: 2013.12.24
 * Last Updated : 2013.12.24
 * Author		: Woo Jong Ho
 * Description  : 코드검색 유형을 위한 Enumerator
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2012
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.ComponentModel;

namespace GMINPOP.View
{
	/// <summary>
	/// 코드검색유형
	/// </summary>
	public enum CodeHelpTypeEnum
	{		
		[Description("공통코드검색")]		
		GetCommonCode,

		[Description("편집권한목록")]
		GetPermission,

		[Description("메뉴검색")]
		GetMenus,

		[Description("모듈검색")]
		GetModules,

		[Description("화면검색")]
		GetViews,

		[Description("권한그룹검색")]
		GetRoles,

		[Description("사용자에 부여된 권한그룹목록")]
		GetRolesInUser,

		[Description("사용자에 부여되지 않은 권한그룹목록")]
		GetRolesNotInUser,

		[Description("화면에 부여된 권한그룹목록")]
		GetRolesInView,

		[Description("화면에 부여되지 않은 권한그룹목록")]
		GetRolesNotInView,

		[Description("사용자그룹에 부여된 권한그룹목록")]
		GetRolesInGroup,

		[Description("사용자그룹에 부여되지 않은 권한그룹목록")]
		GetRolesNotInGroup,

		[Description("사용자검색")]
		GetUsers,

		[Description("사용자그룹에 부여된 사용자목록")]
		GetUsersInGroup,

		[Description("사용자그룹에 부여되지 않은 사용자목록")]
		GetUsersNotInGroup,

		[Description("사용자그룹검색")]
		GetGroups,

		[Description("사용자에 부여된 사용자그룹목록")]
		GetGroupsInUser,

		[Description("사용자에 부여되지 않은 사용자그룹목록")]
		GetGroupsNotInUser,

		[Description("개발자그룹에 소속된 사용자 검색")]		
		GetUsersInDevGroup,

		[Description("검수자그룹에 소속된 사용자 검색")]
		GetUsersInTftGroup,

		[Description("거래처검색")]
		GetCustomers,

		[Description("매출거래처검색")]
		GetCustomersSale,

        [Description("매입거래처검색")]
        GetCustomersPurc,

		[Description("부서별 매출거래처검색")]
		GetCustomersSaleDept,

		[Description("파트너검색")]
		GetPartners,

		[Description("벤더검색")]
		GetVendors,

		[Description("표준상품검색")]
		GetStdProducts,

		[Description("상품검색")]
		GetPrdtItem,

        [Description("MD별상품검색")]
        GetPrdtItemByMd,

		[Description("상품검색")]
		GetProducts,

		[Description("재고속성별 상품검색")]
		GetProductsByInv,

        [Description("재고상태별 상품검색")]
        GetProductsByConGrpInv,

        [Description("상세속성별 상품검색")]
        GetProductsByInvDtl,

        [Description("재고속성(위치)별 상품검색")]
        GetProductsByInvLoc,

		[Description("상품검색")]
		GetProductsBySale,

		[Description("상품분류검색")]
		GetPrdtCategory,

		[Description("분석분류검색")]
		GetPrdtAnlCategory,

		[Description("스펙분류검색")]
		GetPrdtSpecCategory,

		[Description("PDC벤더구분검색")]
		GetPrdtPdc,

		[Description("PDC벤더구분(벤더)검색")]
		GetPrdtPdcVd,

		[Description("PDC벤더구분(PL)검색")]
		GetPrdtPdcPl,

		[Description("스펙분류선택")]
		GetPrdtSpecCategoryNotInCatSpcMap,

		[Description("창고검색")]
		GetWarehouses,

		[Description("창고검색")]
		GetWarehousesFind,

		[Description("부서별 창고검색")]
		GetWarehousesDept,

		[Description("AS 창고검색")]
		GetWarehousesAs,

		[Description("사원검색")]
		GetEmployees,

		[Description("전체사원검색")]
		GetEmployeesAll,

		[Description("매입담당검색")]
		GetEmployeesPm,

		[Description("부서별 매입담당 검색")]
		GetEmployeesPmByDept,

		[Description("영업담당 검색")]
		GetEmployeesCam,

		[Description("부서별 영업담당 검색")]
		GetEmployeesCamByDept,

		[Description("물류사원 검색")]
		GetEmployeesDelv,

		[Description("사원검색(MS)")]
		GetEmployeesMs,

		[Description("사원검색(IS)")]
		GetEmployeesIs,

		[Description("부서검색")]
		GetDepartments,	

		[Description("회사검색")]
		GetCompanies,

		[Description("사원별 회사검색")]
		GetCompaniesEmployee,

		[Description("최상위 프로젝트 검색")]
		GetRootProjects,

		[Description("프로젝트검색")]
		GetProjects,

		[Description("프로젝트 처리상태")]
		GetProjectStatus,

		[Description("상위공통코드검색")]
		GetCodeMstParent,

		[Description("상세공통코드검색")]
		GetCodeMst,

        [Description("공통코드검색")]
        GetCd4000m,

        [Description("상위부서검색")]
        GetUporgno,

        [Description("도메인구분")]
		GetDomainType,

        [Description("상위부서코드검색")]
        GetDeptMstParent,

		[Description("시도검색")]
		GetZipSido,

		[Description("시군구검색")]
		GetZipSigungu,

		[Description("여신기일검색")]
		GetCrlmMst,

		[Description("승인문서코드검색")]
		GetAprvDocMst,

		[Description("거래처 거래구분 검색")]
		GetTxnTpCd,

		[Description("데모/대여 검색")]
		GetRentMst,

		[Description("계약정보 검색")]
		GetContract,

		[Description("AS고객 검색")]
		GetAsUser,

		[Description("CRM문서 검색")]
		GetIfCrm,

        [Description("전자결재문서 검색")]
        GetIfElecDoc,

		[Description("전자결재문서 검색")]
		GetIfElecDocByFormtp,

		[Description("배송정책검색")]
		GetDelivPlcTp,

		[Description("배송차수검색")]
		GetDelivPlcNo,

		[Description("벤더검색")]
		GetCustVendor,

		[Description("배송기사검색")]
		GetDriverMst,

		[Description("연체자료검색")]
		GetCrdtOverdue,

		[Description("견적서상품사양")]
		GetEstPrdtSpec,

        [Description("분석카테고리(대)")]
        GetPrdtAnlL,

        [Description("분석카테고리(중)")]
        GetPrdtAnlM,

        [Description("분석카테고리(소)")]
        GetPrdtAnlS,

        [Description("본부검색")]
        GetDepartmentsUp,

        [Description("상위부서별 부서 검색")]
        GetDepartmentsUpByDept,

		[Description("결제예정일 검색")]
		GetSettDtByCrlmcd,

		[Description("입금구분(입금등록용)")]
		GetDpstTpByDpst,

        /// <summary>
        /// 조직검색
        /// </summary>
        [Description("조직검색")]
        GetCd1200m,

        /// <summary>
        /// 조직검색(트리)
        /// </summary>
        [Description("조직검색")]
        GetCd1200mv2,

        /// <summary>
        /// 구성원검색
        /// </summary>
        [Description("구성원검색")]
        GetCd1400m,

        /// <summary>
        /// 품목코드검색
        /// </summary>
        [Description("품목코드검색")]
        GetRm1000m,

        /// <summary>
        /// 품목검색
        /// </summary>
        [Description("품목검색")]
        GetRm1000mv2,

        /// <summary>
        /// 작업투입 시작여부 검색
        /// </summary>
        [Description("자재 투입 시작여부")]
        GetRm3020m_Styn,

        [Description("자재 투입 시작여부")]
        GetPm3000m_Comyn,

        /// <summary>
        /// 거래처검색
        /// </summary>
        [Description("거래처검색")]
        GetCd1600m,

        /// <summary>
        /// 제품검색
        /// </summary>
        [Description("제품검색")]
        GetPd1000m,

        /// <summary>
        /// POP품목검색(LOT관리)
        /// </summary>
        [Description("POP품목검색(LOT관리)")]
        GetPd1000mv4,

        /// <summary>
        /// 재직중인 구성원
        /// </summary>
        [Description("재직중인 구성원")]
        GetCd1400mAndCd1200m,

        /// <summary>
        /// 거래처검색
        /// </summary>
        [Description("거래처검색")]
        GetCd1600mv2,

        /// <summary>
        /// 수주검색
        /// </summary>
        [Description("수주검색")]
        GetSm3000m,

        /// <summary>
        /// 출고지시서검색
        /// </summary>
        [Description("출고지시서검색")]
        GetPd5200m,

        /// <summary>
        /// 출고지시서검색
        /// </summary>
        [Description("출고지시서검색")]
        GetCd4000mPd1370,

        /// <summary>
        /// 작업자 검색
        /// </summary>
        [Description("작업자검색")]
        GetCd1200mWorker,

        /// <summary>
        /// 작업자 검색
        /// </summary>
        [Description("입고불량현황검색")]
        GetPopBadList,

        /// <summary>
        /// 자재시리얼 검색
        /// </summary>
        [Description("자재시리얼검색")]
        GetPd6150mList,

        /// <summary>
        /// 기타정보 확인
        /// </summary>
        [Description("기타정보 확인")]
        GetEtcinfo,

        /// <summary>
        /// LOT사용여부
        /// </summary>
        [Description("LOT사용여부")]
        GetPd1000mLot
    }
}
