Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Public Class Categoria
    Public Property Id As Integer

    <Required(ErrorMessage:="El nombre del producto es obligatorio")>
    <StringLength(30, ErrorMessage:="La descripcion no puede superar los 30 caracteres")>
    Public Property Descripcion As String

End Class
