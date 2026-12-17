using System;

namespace Csharp2.AggregatorDeliveryRatesCheckout;

public class ShippingCalculationService
{
    public async Task<DeliveryRate?> PollingSingleProviderAsync(ProviderConfiguration providerConfiguration, CancellationToken ct)
    {
        try
        {
            await Task.Delay(providerConfiguration.ResponceTimeMs, ct); // ожидание мгновенно прервется при отмене   

            if (providerConfiguration.NetworkFailure == true) throw new HttpRequestException();

            // генерируем новый DeliveryRate на основе данных providerConfiguration
            var deliveryRate = new DeliveryRate(providerConfiguration.ServiceName, providerConfiguration.Price, providerConfiguration.ResponceTimeMs);

            return deliveryRate;

        }
        catch (OperationCanceledException)
        {
            return null;

        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<List<DeliveryRate>> PollingAllProvidersAsync(IEnumerable<ProviderConfiguration> providers, CancellationToken ct)
    {
        /*
        Если параметр IEnumerable - значит что метод примет любую коллекцию, без права менять ее состав(Add/Remove)
        */

        // List<Task<ProviderConfiguration>> provgood = new();

        // foreach (var pr in providers)
        // {
        //     var t = PollingSingleProvider(pr, ct);
        //     provgood.Add(t);
        // }


        /*
            .Where() - фильтр.
            .Select() - трансформация
        */

        var list = providers.Select(b => PollingSingleProviderAsync(b, ct)).ToList();
        // Select() - ленивый, он ниче не запускает пока не начнут перебирать.
        // ToList() - прокручивает коллекцию прямо щас. таймера запустились одновременно

        var providersConfigurations = await Task.WhenAll(list); // завершиться когда все 4 таски завершатся. Получу массив результатов

        return providersConfigurations.Where(b => b != null).Select(q => q!).ToList();
        /*  WhenAll вернул T?[], где у упавших/отмененных провайдеров null
            .Where(b => b != null) - выбрасывает все null на этапе выполнения
            .Select(q => q!) - сообщает что после фильтрации null там гарантировано нет. T? -> T // по идеи можно без него
        
        */

        // я потерялся в типах и коллекций

    }
}
