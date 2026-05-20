# GUID to NUM

Basit bir .NET 8 konsol uygulamasıdır. Proje, örnek bir GUID değerinin harflerini A=1, B=2, ..., Z=26 şeklinde sayıya çevirir ve sonuç olarak sadece sayısal karakterler üretir.

## Özellikler

- `net8.0` hedef çatısıyla hazırlanmıştır
- GUID içindeki `-` karakterlerini kaldırır
- Harfleri küçük harfe çevirir
- Harfleri `A=1`, `B=2`, ..., `Z=26` sıralamasıyla sayı değerlerine dönüştürür
- Sonuç olarak yalnızca sayı karakterleri içeren bir çıktı üretir

## Kullanım

1. Proje klasöründe terminal açın.
2. Aşağıdaki komutu çalıştırın:

```bash
dotnet run
```

3. Program sabit olarak `Program.cs` içinde tanımlı `data` değişkenindeki GUID değerini dönüştürür ve sonucu konsola yazar.

## Dosyalar

- `Program.cs`: Uygulamanın ana kodu
- `csproje.csproj`: .NET projesi yapılandırması

## Geliştirme

- Farklı bir GUID ile çalışmak için `Program.cs` içindeki `data` değişkenini değiştirin.
- Dönüştürme mantığını genişletmek veya başka dönüştürme kuralları eklemek için `SayiYap` fonksiyonunu güncelleyebilirsiniz.
