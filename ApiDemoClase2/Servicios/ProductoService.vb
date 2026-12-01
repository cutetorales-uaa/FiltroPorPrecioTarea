Imports Microsoft.AspNetCore.Mvc

Public Class ProductoService

    Private ReadOnly repository As ProductoRepository

    Private ReadOnly CategoriaRepository As CategoriaRepository

    Public Sub New(repository As ProductoRepository,
                   categoriaRepository As CategoriaRepository
                   )

        Me.repository = repository
        Me.categoriaRepository = categoriaRepository
    End Sub

    Public Function Crear(dto As ProductoCreateDTO) As ProductoResponseDTO

        If repository.ExistePorNombre(dto.Nombre) Then
            Return Nothing
        End If

        Dim producto As New Producto With {
        .Nombre = dto.Nombre,
        .Precio = dto.Precio,
        .CategoriaID = dto.CategoriaID
        }

        repository.Agregar(producto)
        Return New ProductoResponseDTO With {
        .Nombre = producto.Nombre,
        .Precio = producto.Precio
        }

    End Function

    Public Function ObtenerTodos() As List(Of ProductoResponseDTO)
        Dim productos = repository.ObtenerTodos()

        Return productos.Select(
            Function(producto) New ProductoResponseDTO With {
            .Nombre = producto.Nombre,
            .Precio = producto.Precio,
            .NombreCategoria = producto.NombreCategoria
            }).ToList()

    End Function

    Public Function ObtenerporId(id As Integer) As Producto
        Return repository.ObtenerporId(id)
    End Function

    Public Function Modificar(id As Integer, productoModificado As Producto) As Producto
        Dim producto = repository.ObtenerporId(id)
        If producto Is Nothing Then
            Return Nothing
        End If

        producto.Nombre = productoModificado.Nombre
        producto.Precio = productoModificado.Precio

        repository.Modificar(producto)

        Return producto

    End Function

    Public Function Eliminar(id As Integer) As Boolean
        Dim producto = repository.ObtenerporId(id)
        If producto Is Nothing Then
            Return False
        End If

        repository.Eliminar(producto)
        Return True

    End Function

    Public Function ObtenerPorCategoria(categoriaId As Integer) As List(Of ProductoResponseDTO)

        If Not repository.ExisteCategoria(categoriaId) Then
            Return Nothing
        End If

        Dim productos = repository.ObtenerPorCategoria(categoriaId)

        Return productos.Select(
            Function(producto) New ProductoResponseDTO With {
                .Nombre = producto.Nombre,
                .Precio = producto.Precio,
                .NombreCategoria = producto.Categoria.Descripcion
            }).ToList()

    End Function

End Class
