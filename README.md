# Divide
The world divided

## Generating a hex map

To generate a map from a prefab, add `GridManagement`, `HexGridGenerator`, and
`GridManager` to the same GameObject. Set the width, height, hex size, orientation,
and tile prefab on `GridManagement`. `GridManager` detects that configuration and
uses `HexGridGenerator` with the positions calculated by `HexMatrixs`.

The prefab can be any GameObject. Add the `Tiles` component only if you want its
hover/selection behavior; the generator also assigns its grid coordinates when
that component is present. Without `GridManagement`, `GridManager` keeps using its
existing square-grid settings.
