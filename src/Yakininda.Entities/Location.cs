namespace Yakininda.Entities;

// Konum üç seviyeli tutulur: İl → İlçe → Mahalle.
// Açık adres hiçbir yerde saklanmaz; yakınlık mahalle/ilçe eşleşmesiyle bulunur.

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<District> Districts { get; set; } = new();
}

public class District
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public int CityId { get; set; }
    public City? City { get; set; }

    public List<Neighborhood> Neighborhoods { get; set; } = new();
}

public class Neighborhood
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public int DistrictId { get; set; }
    public District? District { get; set; }
}
