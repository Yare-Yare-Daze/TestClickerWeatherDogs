using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class DogService : IDogService
{
    private const string BreedsUrl = "https://dogapi.dog/api/v2/breeds";

    public async Task<DogBreedListItem[]> GetBreedsAsync(int take, CancellationToken cancellationToken)
    {
        var json = await UnityWebRequestExtensions.GetTextAsync(BreedsUrl, cancellationToken);
        var response = JsonUtility.FromJson<DogBreedsResponse>(json);

        if (response == null || response.data == null)
        {
            throw new Exception("Dog API did not return breeds list.");
        }

        return response.data
            .Where(item => item != null && item.attributes != null && !string.IsNullOrWhiteSpace(item.id))
            .Take(Mathf.Max(1, take))
            .Select(item => new DogBreedListItem
            {
                Id = item.id,
                Name = item.attributes.name
            })
            .ToArray();
    }

    public async Task<DogBreedFact> GetBreedFactAsync(string breedId, CancellationToken cancellationToken)
    {
        var url = $"{BreedsUrl}/{breedId}";
        var json = await UnityWebRequestExtensions.GetTextAsync(url, cancellationToken);
        var response = JsonUtility.FromJson<DogBreedDetailResponse>(json);

        if (response == null || response.data == null || response.data.attributes == null)
        {
            throw new Exception("Dog API did not return breed details.");
        }

        return new DogBreedFact
        {
            Name = response.data.attributes.name,
            Description = response.data.attributes.description
        };
    }
}

