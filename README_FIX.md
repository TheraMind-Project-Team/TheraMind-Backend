# ✅ الإصلاحات اللي اتعملت

## المشكلة الأصلية
الـ .NET كان بيشتغل على **بورت 5000** — ونفس البورت ده كان مكتوب hardcoded في الكود للـ Flask.
لما الـ Swagger بيبعت request للـ Avatar API، الـ .NET كان بيحاول يتكلم مع نفسه ← الـ app بيتعلق.

---

## الإصلاحات

### 1. `appsettings.json`
أُضيف section جديد للـ Flask URLs:
```json
"FlaskApi": {
  "AvatarBaseUrl": "http://127.0.0.1:5001",
  "ChatBaseUrl":   "http://127.0.0.1:5001"
}
```
> **شغّل الـ Flask على بورت 5001** (مش 5000) عشان ميتعارضش مع الـ .NET.

---

### 2. `Program.cs`
- حُذف التسجيل المكرر لـ `AddHttpContextAccessor`
- الـ `HttpClient` لـ AvatarService و RidgeModel بيقرأ الـ BaseAddress من الـ config
- أُضيف `Timeout = 120s` للـ AvatarService (المودل بياخد وقت)

---

### 3. `AvatarService.cs`
- الـ URL بقى relative (`"analyze"` بدل `"http://127.0.0.1:5000/analyze"`)
- تحسين رسائل الـ Error في الـ Console

---

### 4. `RidgeModel.cs`
- الـ URL بقى relative (`"chat"` بدل `"http://127.0.0.1:5000/chat"`)

---

### 5. `AvatarController.cs`
- أُضيف endpoint جديد `POST /api/Avatar/reset-session`
- رسائل خطأ أوضح (502 بدل 500)

---

## طريقة التشغيل الصح

```
Flask  ← بورت 5001  (شغّله بـ: flask run --port 5001)
.NET   ← بورت 7151  (شغّله بـ: dotnet run)
```

لو محتاج تغير البورت، غيّره في `appsettings.json` فقط:
```json
"FlaskApi": {
  "AvatarBaseUrl": "http://127.0.0.1:XXXX"
}
```
