using System;
using System.Threading;
using System.Threading.Tasks;

[Serializable]
public class DogBreedsResponse
{
    public DogBreedData[] data;
}

[Serializable]
public class DogBreedDetailResponse
{
    public DogBreedData data;
}

[Serializable]
public class DogBreedData
{
    public string id;
    public DogBreedAttributes attributes;
}

[Serializable]
public class DogBreedAttributes
{
    public string name;
    public string description;
}

public struct DogBreedListItem
{
    public string Id;
    public string Name;
}

public struct DogBreedFact
{
    public string Name;
    public string Description;
}

public interface IDogService
{
    Task<DogBreedListItem[]> GetBreedsAsync(int take, CancellationToken cancellationToken);
    Task<DogBreedFact> GetBreedFactAsync(string breedId, CancellationToken cancellationToken);
}

