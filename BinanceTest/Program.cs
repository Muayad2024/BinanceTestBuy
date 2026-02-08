using Binance.Net.Clients;
using Binance.Net.Enums;
using CryptoExchange.Net.Authentication;

// 1. Create the client
BinanceRestClient restClient = new BinanceRestClient();

// 2. Set API credentials (required for trading)
restClient.SetApiCredentials(new ApiCredentials("YOUR_API_KEY", "YOUR_API_SECRET"));

// 3. Place a Limit Buy order
var orderResult = await restClient.SpotApi.Trading.PlaceOrderAsync(
    symbol: "BTCUSDT",
    side: OrderSide.Buy,
    type: SpotOrderType.Limit,
    quantity: 0.001m,
    price: 50000m,
    timeInForce: TimeInForce.GoodTillCanceled
);

// 4. Check the result
if (orderResult.Success)
{
    Console.WriteLine($"Order placed! Order ID: {orderResult.Data.Id}");
}
else
{
    Console.WriteLine($"Order failed: {orderResult.Error.Message}");
}