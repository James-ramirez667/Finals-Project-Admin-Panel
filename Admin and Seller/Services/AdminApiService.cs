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
    public string? SellerStatus { get; set; }
    public DateTime? SellerRequestedAt { get; set; }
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

public sealed class SellerVerificationRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public string ContactNumber { get; set; } = "";
    public string GeographicAddress { get; set; } = "";
    public string GovernmentIdType { get; set; } = "";
    public string GovernmentIdFilePath { get; set; } = "";
    public string? RsbsaFilePath { get; set; }
    public string? EndorsementFilePath { get; set; }
    public string Status { get; set; } = "Pending";
    public string? AdminRemarks { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
}

public class AdminApiService
{
    private readonly HttpClient _http;

    public bool IsLoading { get; private set; }
    public bool IsLoadingSellerEligibility { get; private set; }
    public bool IsLoadingVerifications { get; private set; }
    public List<AdminUserItem> Users { get; private set; } = new();
    public List<AdminProductItem> Products { get; private set; } = new();
    public List<AdminOrderItem> Orders { get; private set; } = new();
    public List<DeliveryRateItem> DeliveryRates { get; private set; } = new();
    public List<CategoryItem> Categories { get; private set; } = new();
    public List<SellerVerificationRecord> SellerVerifications { get; private set; } = new();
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
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));

            var usersTask = _http.GetFromJsonAsync<List<AdminUserItem>>("api/admin/users", cts.Token);
            var productsTask = _http.GetFromJsonAsync<List<AdminProductItem>>("api/admin/products", cts.Token);
            var ordersTask = _http.GetFromJsonAsync<List<AdminOrderItem>>("api/admin/orders", cts.Token);
            var deliveryRatesTask = _http.GetFromJsonAsync<List<DeliveryRateItem>>("api/delivery-rates", cts.Token);
            var categoriesTask = _http.GetFromJsonAsync<List<CategoryItem>>("api/categories", cts.Token);

            await Task.WhenAll(usersTask, productsTask, ordersTask, deliveryRatesTask, categoriesTask);

            Users = usersTask.Result ?? new();
            Products = productsTask.Result ?? new();
            Orders = ordersTask.Result ?? new();
            DeliveryRates = deliveryRatesTask.Result ?? new();
            Categories = categoriesTask.Result ?? new();
        }
        catch (OperationCanceledException)
        {
            LastError = "Request timed out while loading admin data. Check that FarmDatabaseAPI is running.";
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

    public async Task<(bool Success, string Message)> LoadSellerEligibilityAsync()
    {
        IsLoadingSellerEligibility = true;
        OnChange?.Invoke();

        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            using var response = await _http.GetAsync("api/admin/users", cts.Token);
            if (!response.IsSuccessStatusCode)
                return (false, await ReadErrorAsync(response));

            var users = await response.Content.ReadFromJsonAsync<List<AdminUserItem>>(cancellationToken: cts.Token);
            if (users is null)
                return (false, "The API returned no user eligibility data.");

            Users = users;
            return (true, "Seller eligibility requests refreshed.");
        }
        catch (OperationCanceledException)
        {
            return (false, "Timed out waiting for seller eligibility data. Check that FarmDatabaseAPI is running.");
        }
        catch (Exception ex)
        {
            return (false, ex.InnerException?.Message ?? ex.Message);
        }
        finally
        {
            IsLoadingSellerEligibility = false;
            OnChange?.Invoke();
        }
    }

    public async Task<(bool Success, string Message)> SetSellerEligibilityAsync(int userId, bool approve)
    {
        try
        {
            using var response = await _http.PutAsJsonAsync(
                $"api/admin/users/{userId}/seller-approval",
                new { Approve = approve });
            if (!response.IsSuccessStatusCode)
                return (false, await ReadErrorAsync(response));

            var target = Users.FirstOrDefault(user => user.Id == userId);
            if (target is not null)
            {
                if (approve)
                    target.Role = "Farmer / Producer";
                else if (target.Role == "Farmer / Producer")
                    target.Role = "Consumer";

                target.SellerStatus = approve ? "Approved" : "Declined";
            }

            OnChange?.Invoke();
            return (true, approve ? "Seller eligibility approved." : "Seller eligibility declined.");
        }
        catch (Exception ex)
        {
            return (false, ex.InnerException?.Message ?? ex.Message);
        }
    }

    public async Task<(bool Success, string Message)> LoadSellerVerificationsAsync()
    {
        IsLoadingVerifications = true;
        OnChange?.Invoke();

        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            var list = await _http.GetFromJsonAsync<List<SellerVerificationRecord>>(
                "api/admin/seller-verifications",
                cts.Token);

            SellerVerifications = list ?? new();
            return (true, "Seller verification submissions loaded.");
        }
        catch (OperationCanceledException)
        {
            return (false, "Timed out while loading seller verifications.");
        }
        catch (Exception ex)
        {
            return (false, ex.InnerException?.Message ?? ex.Message);
        }
        finally
        {
            IsLoadingVerifications = false;
            OnChange?.Invoke();
        }
    }

    public async Task<(bool Success, string Message)> ReviewSellerVerificationAsync(
        int verificationId,
        bool approve,
        string? remarks = null)
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            using var response = await _http.PutAsJsonAsync(
                $"api/admin/seller-verifications/{verificationId}/review",
                new { Approve = approve, Remarks = remarks },
                cts.Token);

            if (!response.IsSuccessStatusCode)
                return (false, await ReadErrorAsync(response));

            await LoadSellerVerificationsAsync();
            await LoadSellerEligibilityAsync();

            return (true, approve
                ? "Seller verification approved. User promoted to Farmer / Producer."
                : "Seller verification declined.");
        }
        catch (Exception ex)
        {
            return (false, ex.InnerException?.Message ?? ex.Message);
        }
    }

    public string GetDocumentUrl(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return "";

        if (Uri.TryCreate(relativePath, UriKind.Absolute, out _))
            return relativePath;

        var baseUri = _http.BaseAddress?.ToString().TrimEnd('/') ?? "";
        return $"{baseUri}/{relativePath.TrimStart('/')}";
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
