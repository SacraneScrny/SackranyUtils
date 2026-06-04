# Sackrany.Utils

Фундаментальные утилиты, на которые опираются остальные фичи.

**Содержит:**
- `AManager<T>` — ленивый синглтон-MonoBehaviour (сам создаёт GameObject, не требует сцены).
- `CacheRegistry/TypeRegistry<TBase>` — потокобезопасная выдача целочисленных id по типам.
- `Pool` — пулинг (`Pool`, `GameObjectPool`, `PoolManager`, `.POOL()/.RELEASE()`).
- `Tracer` — пер-объектный трейсинг с дампом в файл (`TraceManager`, `ITraceable`).
- `Hash` — `XXHash32`, `StableHash`, `SimpleId`.
- Мелочи: `CoroutineRunner`, `DeferredExecution`, `EmptyGO`.

**Зависимости:** UniTask. **Editor:** нет.

```csharp
public class MyManager : AManager<MyManager> { }   // MyManager.Instance — готово
gameObject.POOL();                                  // взять из пула по имени
```
