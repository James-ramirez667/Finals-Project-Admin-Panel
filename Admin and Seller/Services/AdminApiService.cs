using System.Net.Http.Json;

namespace Admin_and_Seller.Services;

public class AdminUserItem
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string MobileNumber { get; set; } = "";
    public string Role { get; set; } = "";
    public string? Municipality { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; }
    public string FullName => $"{FirstName} {LastName}".Trim();
}

public class AdminProductItem
{
    public int Id { get; set; }
    public int SellerUserId { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public string Unit { get; set; } = "";
    public string Seller { get; set; } = "";
    public string Location { get; set; } = "";
    public int Stock { get; set; }
    public bool Featured { get; set; }
    public string FeaturedRequestStatus { get; set; } = "None";
    public bool IsArchived { get; set; }
}

public class AdminSellerVerificationItem
{
    public int Id { get; set; }
    public int SellerUserId { get; set; }
    public string SellerName { get; set; } = "";
    public string Email { get; set; } = "";
    public string GovernmentIdType { get; set; } = "";
    public string GovernmentIdDocumentUrl { get; set; } = "";
    public string GeographicAddress { get; set; } = "";
    public string ContactDetails { get; set; } = "";
    public string RsbsaRegistration { get; set; } = "";
    public string RsbsaDocumentUrl { get; set; } = "";
    public string AgricultureCertificationType { get; set; } = "";
    public string AgricultureOrganization { get; set; } = "";
    public string AgricultureDocumentUrl { get; set; } = "";
    public DateTime SubmittedAt { get; set; }
    public string Status { get; set; } = "Pending";
    public string AdminNotes { get; set; } = "";
}

public class CategoryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Summary { get; set; } = "";
    public bool IsArchived { get; set; }
}
public class AdminOrderItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public string DeliveryMethod { get; set; } = "";
    public string Municipality { get; set; } = "";
    public string PaymentMethod { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public string OrderStatus { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; }
}

public class DeliveryRateItem
{
    public int Id { get; set; }
    public string Municipality { get; set; } = "";
    public decimal Fee { get; set; }
    public bool IsActive { get; set; }
}

public class AdminApiService
{
    private readonly HttpClient _http;

    public bool IsLoading { get; private set; }
    public List<AdminUserItem> Users { get; private set; } = new();
    public List<AdminProductItem> Products { get; private set; } = new();
    public List<AdminSellerVerificationItem> SellerVerifications { get; private set; } = new();
    public bool IsLoadingSellerVerifications { get; private set; }
    public List<AdminOrderItem> Orders { get; private set; } = new();
    public List<DeliveryRateItem> DeliveryRates { get; private set; } = new();
    public List<CategoryItem> Categories { get; private set; } = new();
    public string? LastError { get; private set; }
    public event Action? OnChange;

    public AdminApiService(IHttpClientFactory httpClientFactory)
    {
        _http = httpClientFactory.CreateClient("FarmApi");
    }

    public async Task LoadAllAsync()
    {
        IsLoading = true;
        LastError = null;
        OnChange?.Invoke();

        try
        {
            var usersTask = _http.GetFromJsonAsync<List<AdminUserItem>>("api/admin/users");
            var productsTask = _http.GetFromJsonAsync<List<AdminProductItem>>("api/admin/products");
            var ordersTask = _http.GetFromJsonAsync<List<AdminOrderItem>>("api/admin/orders");
            var deliveryRatesTask = _http.GetFromJsonAsync<List<DeliveryRateItem>>("api/delivery-rates");
            var categoriesTask = _http.GetFromJsonAsync<List<CategoryItem>>("api/categories");
            await Task.WhenAll(usersTask, productsTask, ordersTask, deliveryRatesTask, categoriesTask);

            Users = usersTask.Result ?? new();
            Products = productsTask.Result ?? new();
            Orders = ordersTask.Result ?? new();
            DeliveryRates = deliveryRatesTask.Result ?? new();
            Categories = categoriesTask.Result ?? new();
        }
        catch (Exception ex)
        {
            LastError = $"Could not load admin data: {ex.InnerException?.Message ?? ex.Message}";
        }
        finally
        {
            IsLoading = false;
            OnChange?.Invoke();
        }
    }

    public async Task<(bool Success, string Message)> SetProductFeaturedAsync(int productId, bool featured)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/admin/products/{productId}/featured", new { Featured = featured });
            if (!response.IsSuccessStatusCode)
                return (false, await ReadErrorAsync(response));

            var target = Products.FirstOrDefault(product => product.Id == productId);
            if (target is not null)
            {
                target.Featured = featured;
                target.FeaturedRequestStatus = featured ? "Approved" : "Declined";
            }

            OnChange?.Invoke();
            return (true, featured ? "Featured product approved." : "Featured product request declined.");
        }
        catch (Exception ex)
        {
            return (false, ex.InnerException?.Message ?? ex.Message);
        }
    }

    public async Task<(bool Success, string Message)> SetProductArchivedAsync(int productId, bool isArchived)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/admin/products/{productId}/archive", new { IsArchived = isArchived });
            if (!response.IsSuccessStatusCode)
                return (false, await ReadErrorAsync(response));

            var target = Products.FirstOrDefault(product => product.Id == productId);
            if (target is not null)
                target.IsArchived = isArchived;

            OnChange?.Invoke();
            return (true, isArchived ? "Product archived." : "Product restored.");
        }
        catch (Exception ex)
        {
            return (false, ex.InnerException?.Message ?? ex.Message);
        }
    }

    public async Task<(bool Success, string Message)> SetUserArchivedAsync(int userId, bool isArchived)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/admin/users/{userId}/archive", new { IsArchived = isArchived });
            if (!response.IsSuccessStatusCode)
                return (false, await ReadErrorAsync(response));

            var target = Users.FirstOrDefault(user => user.Id == userId);
            if (target is not null)
                target.IsArchived = isArchived;

            OnChange?.Invoke();
            return (true, isArchived ? "User archived." : "User restored.");
        }
        catch (Exception ex)
        {
            return (false, ex.InnerException?.Message ?? ex.Message);
        }
    }

    public async Task<(bool Success, string Message)> LoadSellerVerificationsAsync()
    {
        IsLoadingSellerVerifications = true;
        OnChange?.Invoke();

        try
        {
            using var response = await _http.GetAsync("api/admin/seller-verifications");
            if (!response.IsSuccessStatusCode)
                return (false, await ReadErrorAsync(response));

            var verifications = await response.Content.ReadFromJsonAsync<List<AdminSellerVerificationItem>>();
            if (verifications is null)
                return (false, "The API returned no seller verification data.");

            SellerVerifications = verifications;
            return (true, "Seller verification requests refreshed.");
        }
        catch (Exception ex)
        {
            return (false, ex.InnerException?.Message ?? ex.Message);
        }
        finally
        {
            IsLoadingSellerVerifications = false;
            OnChange?.Invoke();
        }
    }

    public async Task<(bool Success, string Message)> ReviewSellerVerificationAsync(int verificationId, string status, string adminNotes)
    {
        if (status is not ("Approved" or "Rejected"))
            return (false, "Choose whether to approve or reject this seller verification.");

        try
        {
            using var response = await _http.PutAsJsonAsync(
                $"api/admin/seller-verifications/{verificationId}/review",
                new { Status = status, AdminNotes = adminNotes.Trim() });
            if (!response.IsSuccessStatusCode)
                return (false, await ReadErrorAsync(response));

            var target = SellerVerifications.FirstOrDefault(item => item.Id == verificationId);
            if (target is not null)
            {
                target.Status = status;
                target.AdminNotes = adminNotes.Trim();
            }

            OnChange?.Invoke();
            return (true, status == "Approved" ? "Seller verification approved." : "Seller verification rejected.");
        }
        catch (Exception ex)
        {
            return (false, ex.InnerException?.Message ?? ex.Message);
        }
    }

    public async Task<(bool Success, string Message)> CreateDeliveryRateAsync(string municipality, decimal fee)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/admin/delivery-rates", new { Municipality = municipality.Trim(), Fee = fee });
            if (!response.IsSuccessStatusCode)
                return (false, await ReadErrorAsync(response));

            var createdRate = await response.Content.ReadFromJsonAsync<DeliveryRateItem>();
            if (createdRate is null)
                return (false, "The API created the delivery rate but returned no rate details. Refresh and verify the rate before retrying.");

            DeliveryRates.Add(createdRate);
            DeliveryRates = DeliveryRates.OrderBy(rate => rate.Municipality == "Other (outside Aklan)" ? 1 : 0).ThenBy(rate => rate.Municipality).ToList();
            OnChange?.Invoke();
            return (true, $"Delivery rate for {createdRate.Municipality} was added.");
        }
        catch (Exception ex)
        {
            return (false, ex.InnerException?.Message ?? ex.Message);
        }
    }

    public async Task<(bool Success, string Message)> UpdateDeliveryRateAsync(int id, decimal fee, bool isActive)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"api/admin/delivery-rates/{id}", new { Fee = fee, IsActive = isActive });
            if (!response.IsSuccessStatusCode)
                return (false, await ReadErrorAsync(response));

            var updatedRate = await response.Content.ReadFromJsonAsync<DeliveryRateItem>();
            if (updatedRate is null)
                return (false, "The API updated the delivery rate but returned no rate details. Refresh and verify the rate before retrying.");

            var index = DeliveryRates.FindIndex(rate => rate.Id == id);
            if (index >= 0)
                DeliveryRates[index] = updatedRate;
            OnChange?.Invoke();
            return (true, $"Delivery rate for {updatedRate.Municipality} was updated.");
        }
        catch (Exception ex)
        {
            return (false, ex.InnerException?.Message ?? ex.Message);
        }
    }

    public async Task<(bool Success, string Message)> DeleteDeliveryRateAsync(int id)
    {
        try
        {
            var response = await _http.DeleteAsync($"api/admin/delivery-rates/{id}");
            if (!response.IsSuccessStatusCode)
                return (false, await ReadErrorAsync(response));

            DeliveryRates.RemoveAll(rate => rate.Id == id);
            OnChange?.Invoke();
            return (true, "Delivery rate removed.");
        }
        catch (Exception ex)
        {
            return (false, ex.InnerException?.Message ?? ex.Message);
        }
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        return string.IsNullOrWhiteSpace(body) ? $"API request failed ({(int)response.StatusCode} {response.ReasonPhrase})." : body.Trim('"');
    }
}
