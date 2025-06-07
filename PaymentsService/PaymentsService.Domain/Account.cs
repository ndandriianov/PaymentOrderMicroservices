using System.ComponentModel.DataAnnotations;

namespace PaymentsService.Domain;

public class Account(int id)
{
    public int Id { get; init; } = id;
    public uint Balance { get; set; } = 0;

    [Timestamp] public byte[]? RowVersion { get; set; }
}