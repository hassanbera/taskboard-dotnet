using System.Text.Json;
using System.Globalization;
namespace App.Common;

public class ApiException(int status, string message) : Exception(message) { public int Status => status; }
public static class Input
{
  public static string Text(JsonElement j, string k, int max, bool required = false)
  {
    if (j.ValueKind != JsonValueKind.Object) throw new ApiException(400, "JSON nesnesi gerekli.");
    if (!j.TryGetProperty(k, out var v)) { if (required) throw new ApiException(400, k + " gerekli."); return ""; }
    if (v.ValueKind != JsonValueKind.String) throw new ApiException(400, k + " metin olmalı.");
    var s = v.GetString()!.Trim(); if (s.Length > max || (required && s.Length == 0)) throw new ApiException(400, k + " geçersiz."); return s;
  }
  public static Guid Id(JsonElement j, string k) { if (!Guid.TryParse(Text(j, k, 36, true), out var id)) throw new ApiException(400, "Geçersiz kimlik."); return id; }
  public static DateOnly Date(JsonElement j, string k) { if (!DateOnly.TryParseExact(Text(j, k, 10, true), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)) throw new ApiException(400, "Geçersiz tarih."); return d; }
  public static string Choice(JsonElement j, string k, params string[] values) { var s = Text(j, k, 30, true); if (!values.Contains(s)) throw new ApiException(400, k + " geçersiz."); return s; }
}
