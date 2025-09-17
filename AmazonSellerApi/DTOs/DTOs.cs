using System;
using System.Collections.Generic;

namespace AmazonSellerApi.DTOs
{
    // Base DTOs without navigation properties
    public class AspNetRoleDto
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
    }

    public class AspNetUserDto
    {
        public string Id { get; set; } = null!;
        public string? Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string? PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public DateTime? LockoutEndDateUtc { get; set; }
        public bool LockoutEnabled { get; set; }
        public int AccessFailedCount { get; set; }
        public string UserName { get; set; } = null!;
    }

    public class AspNetUserClaimDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public string? ClaimType { get; set; }
        public string? ClaimValue { get; set; }
    }

    public class AspNetUserLoginDto
    {
        public string LoginProvider { get; set; } = null!;
        public string ProviderKey { get; set; } = null!;
        public string UserId { get; set; } = null!;
    }

    public class BatchDto
    {
        public int Id { get; set; }
        public int? BatchType { get; set; }
        public string? BatchTypeSpecificData { get; set; }
        public string? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? InsertDate { get; set; }
        public string? ErrorDetail { get; set; }
        public DateTime? ScheduleDate { get; set; }
    }

    public class BatchProcessDto
    {
        public int Id { get; set; }
        public int BodyId { get; set; }
        public DateTime ExecutionDate { get; set; }
        public string? SUserId { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string StatusDescription { get; set; } = null!;
    }

    public class BatchTypeDto
    {
        public int BatchTypeID { get; set; }
        public string? BatchTypeName { get; set; }
    }

    public class BundletypeDto
    {
        public int BundleTypeId { get; set; }
        public string? BundleTypeName { get; set; }
        public bool? IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int? CategoryOrder { get; set; }
        public bool? IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? ParentId { get; set; }
    }

    public class ComponentDto
    {
        public int ComponentId { get; set; }
        public int? CategoryId { get; set; }
        public string? ComponentName { get; set; }
        public decimal? ComponentCost { get; set; }
        public int Allow { get; set; }
        public bool? IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class ComponentBundleDto
    {
        public int ComponentId { get; set; }
        public int BundleTypeId { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class ComponentImageDto
    {
        public int ImageId { get; set; }
        public int ComponentId { get; set; }
        public string? ImageName { get; set; }
        public string? Thumbnail { get; set; }
        public string? Path { get; set; }
        public string? CreatedBy { get; set; }
        public string? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public string? UpdatedDate { get; set; }
        public bool? IsPrimary { get; set; }
        public int ImageSize { get; set; }
    }

    public class PriorityDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class SKUDto
    {
        public int SKUId { get; set; }
        public string? SKUCode { get; set; }
        public int? BundleTypeId { get; set; }
        public decimal? ComponentCost { get; set; }
        public decimal? ShippingFee { get; set; }
        public decimal? SellingPrice { get; set; }
        public decimal? AmazonFee { get; set; }
        public decimal? TotalCost { get; set; }
        public string? ASINNumber { get; set; }
        public string? PTitle { get; set; }
        public string? MainImageUrl { get; set; }
        public string? SellerKey { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class SKUDetailDto
    {
        public int? SKUId { get; set; }
        public int? ComponentId { get; set; }
        public decimal? ComponentCost { get; set; }
        public int? Qty { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class SchedularLogDto
    {
        public int Id { get; set; }
        public DateTime SceduledDate { get; set; }
        public int Count { get; set; }
    }

    public class SellerDto
    {
        public int SellerId { get; set; }
        public string Name { get; set; } = null!;
        public string SellerKey { get; set; } = null!;
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class SkuBulkExecutionDto
    {
        public int Id { get; set; }
        public DateTime ExecutionDate { get; set; }
        public int? UserId { get; set; }
        public int SkuId { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal ProposedSellingPrice { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string? SUserId { get; set; }
        public int? BatchId { get; set; }
        public string StatusDescription { get; set; } = null!;
    }

    public class WorkTaskDto
    {
        public int Id { get; set; }
        public int? WorkflowId { get; set; }
        public int? SKUId { get; set; }
        public int? PriorityId { get; set; }
        public string? AssignUserId { get; set; }
        public DateTime? DueDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? Note { get; set; }
        public DateTime? CreatedDt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDt { get; set; }
        public string? Status { get; set; }
    }

    public class UserDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Email { get; set; }
        public string UserId { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }

    public class UserSellerDto
    {
        public string UserId { get; set; } = null!;
        public int SellerId { get; set; }
    }

    public class WorkflowDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    // DTOs with nested objects for detailed views
    public class AspNetUserDetailDto : AspNetUserDto
    {
        public List<AspNetUserClaimDto> UserClaims { get; set; } = new();
        public List<AspNetUserLoginDto> UserLogins { get; set; } = new();
        public List<UserDetailDto> UserDetails { get; set; } = new();
        public UserSellerDto? UserSeller { get; set; }
        public List<AspNetRoleDto> Roles { get; set; } = new();
    }

    public class CategoryDetailDto : CategoryDto
    {
        public CategoryDto? Parent { get; set; }
        public List<CategoryDto> Children { get; set; } = new();
        public List<ComponentDto> Components { get; set; } = new();
    }

    public class ComponentDetailDto : ComponentDto
    {
        public CategoryDto? Category { get; set; }
        public List<SKUDetailDto> SKUDetails { get; set; } = new();
        public List<ComponentBundleDto> ComponentBundles { get; set; } = new();
    }

    public class SKUDetailedDto : SKUDto
    {
        public List<SkuBulkExecutionDto> SkuBulkExecutions { get; set; } = new();
        public List<SKUDetailDto> SKUDetails { get; set; } = new();
        public SellerDto? Seller { get; set; }
        public BundletypeDto? BundleType { get; set; }
    }

    public class SKUDetailCompleteDto : SKUDetailDto
    {
        public SKUDto? SKU { get; set; }
        public ComponentDto? Component { get; set; }
    }

    public class PriorityDetailDto : PriorityDto
    {
        public List<WorkTaskDto> WorkTasks { get; set; } = new();
    }

    public class WorkTaskDetailDto : WorkTaskDto
    {
        public SKUDto? SKU { get; set; }
        public PriorityDto? Priority { get; set; }
    }

    public class SellerDetailDto : SellerDto
    {
        public List<UserSellerDto> UserSellers { get; set; } = new();
        public List<SKUDto> SKUs { get; set; } = new();
    }

    public class BatchProcessDetailDto : BatchProcessDto
    {
        public List<SkuBulkExecutionDto> SkuBulkExecutions { get; set; } = new();
    }

    public class SkuBulkExecutionDetailDto : SkuBulkExecutionDto
    {
        public BatchProcessDto? Batch { get; set; }
        public SKUDto? Sku { get; set; }
    }

    public class UserSellerDetailDto : UserSellerDto
    {
        public SellerDto Seller { get; set; } = null!;
        public AspNetUserDto User { get; set; } = null!;
    }

    public class UserDetailCompleteDto : UserDetailDto
    {
        public AspNetUserDto User { get; set; } = null!;
    }

    public class ComponentBundleDetailDto : ComponentBundleDto
    {
        public BundletypeDto? BundleType { get; set; }
    }

    public class BundletypeDetailDto : BundletypeDto
    {
        public List<SKUDto> SKUs { get; set; } = new();
    }

    // Historical/Backup DTOs
    public class BundleTypeOldDto
    {
        public int BundleTypeId { get; set; }
        public string? BundleTypeName { get; set; }
        public bool? IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class CategoryOldDto
    {
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int? CategoryOrder { get; set; }
        public bool? IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? ParentId { get; set; }
    }

    public class ComponentOldDto
    {
        public int ComponentId { get; set; }
        public int? CategoryId { get; set; }
        public string? ComponentName { get; set; }
        public decimal? ComponentCost { get; set; }
        public int Allow { get; set; }
        public bool? IsActive { get; set; }
    }

    public class SKUDetail33rdDto
    {
        public int? SKUId { get; set; }
        public int? ComponentId { get; set; }
        public decimal? ComponentCost { get; set; }
        public int? Qty { get; set; }
    }

    public class SKUDetailCardinalDto
    {
        public int? SKUId { get; set; }
        public int? ComponentId { get; set; }
        public decimal? ComponentCost { get; set; }
        public int? Qty { get; set; }
    }

    public class SKU33rdDto
    {
        public int SKUId { get; set; }
        public string? SKUCode { get; set; }
        public int? BundleTypeId { get; set; }
        public decimal? ComponentCost { get; set; }
        public decimal? ShippingFee { get; set; }
        public decimal? SellingPrice { get; set; }
        public decimal? AmazonFee { get; set; }
        public decimal? TotalCost { get; set; }
        public string? ASINNumber { get; set; }
        public string? PTitle { get; set; }
        public string? MainImageUrl { get; set; }
    }

    public class SKUCardinalDto
    {
        public int SKUId { get; set; }
        public string? SKUCode { get; set; }
        public int? BundleTypeId { get; set; }
        public decimal? ComponentCost { get; set; }
        public decimal? ShippingFee { get; set; }
        public decimal? SellingPrice { get; set; }
        public decimal? AmazonFee { get; set; }
        public decimal? TotalCost { get; set; }
        public string? ASINNumber { get; set; }
        public string? PTitle { get; set; }
        public string? MainImageUrl { get; set; }
    }

    public class MigrationHistoryDto
    {
        public string MigrationId { get; set; } = null!;
        public string ContextKey { get; set; } = null!;
        public byte[] Model { get; set; } = null!;
        public string ProductVersion { get; set; } = null!;
    }

    public class HistoryStoreDto
    {
        public DateTime Timemark { get; set; }
        public string TableName { get; set; } = null!;
        public string PkDateSrc { get; set; } = null!;
        public string PkDateDest { get; set; } = null!;
        public short RecordState { get; set; }
    }

    public class Sku20210225Dto
    {
        public int SKUId { get; set; }
        public string? SKUCode { get; set; }
        public int? BundleTypeId { get; set; }
        public decimal? ComponentCost { get; set; }
        public decimal? ShippingFee { get; set; }
        public decimal? SellingPrice { get; set; }
        public decimal? AmazonFee { get; set; }
        public decimal? TotalCost { get; set; }
        public string? ASINNumber { get; set; }
        public string? PTitle { get; set; }
        public string? MainImageUrl { get; set; }
        public string? SellerKey { get; set; }
    }
}