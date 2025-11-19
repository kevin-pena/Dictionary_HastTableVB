Imports System
Imports System.Collections.Generic

Namespace Dictionary_HashTable

    Friend Class TablaHash(Of TKey, TValue)

        Private Const TAMANO As Integer = 10
        Private tabla As LinkedList(Of (clave As TKey, valor As TValue))()

        Public Sub New()
            tabla = New LinkedList(Of (TKey, TValue))(TAMANO - 1) {}
        End Sub

        Private Function FuncionHash(clave As TKey) As Integer
            Dim hash As Integer = clave.GetHashCode()
            If hash < 0 Then hash = -hash
            Return hash Mod TAMANO
        End Function

        Public Sub Insertar(clave As TKey, valor As TValue)
            Dim indice As Integer = FuncionHash(clave)

            If tabla(indice) Is Nothing Then
                tabla(indice) = New LinkedList(Of (TKey, TValue))()
            End If

            For Each par In tabla(indice)
                If par.clave.Equals(clave) Then
                    Console.WriteLine($"La clave '{clave}' ya existe. Se reemplazará el valor anterior.")
                    tabla(indice).Remove(par)
                    tabla(indice).AddLast((clave, valor))
                    Return
                End If
            Next

            tabla(indice).AddLast((clave, valor))
            Console.WriteLine($"Clave '{clave}' insertada en el índice {indice}.")
        End Sub

        Public Function Buscar(clave As TKey) As TValue
            Dim indice As Integer = FuncionHash(clave)

            If tabla(indice) IsNot Nothing Then
                For Each par In tabla(indice)
                    If par.clave.Equals(clave) Then
                        Return par.valor
                    End If
                Next
            End If

            Return Nothing
        End Function

        Public Function Eliminar(clave As TKey) As Boolean
            Dim indice As Integer = FuncionHash(clave)

            If tabla(indice) IsNot Nothing Then
                For Each par In tabla(indice)
                    If par.clave.Equals(clave) Then
                        tabla(indice).Remove(par)
                        Console.WriteLine($"Clave '{clave}' eliminada correctamente.")
                        Return True
                    End If
                Next
            End If

            Console.WriteLine($"La clave '{clave}' no fue encontrada.")
            Return False
        End Function

        Public Sub Mostrar()
            Console.WriteLine(vbLf & "TABLA HASH")

            For i As Integer = 0 To TAMANO - 1
                Console.Write($"[{i}] ")

                If tabla(i) IsNot Nothing AndAlso tabla(i).Count > 0 Then
                    Dim primero As Boolean = True

                    For Each par In tabla(i)
                        If Not primero Then Console.Write(" -> ")
                        Console.Write($"({par.clave}, {par.valor})")
                        primero = False
                    Next
                Else
                    Console.Write("Vacío")
                End If

                Console.WriteLine()
            Next
        End Sub

        Public Sub Clear()
            For i As Integer = 0 To TAMANO - 1
                tabla(i)?.Clear()
            Next

            Console.WriteLine("La tabla hash ha sido limpiada por completo.")
        End Sub

        Public Function Count() As Integer
            Dim total As Integer = 0

            For i As Integer = 0 To TAMANO - 1
                If tabla(i) IsNot Nothing Then
                    total += tabla(i).Count
                End If
            Next

            Return total
        End Function

        Public Function ContainsKey(clave As TKey) As Boolean
            Dim indice As Integer = FuncionHash(clave)

            If tabla(indice) IsNot Nothing Then
                For Each par In tabla(indice)
                    If par.clave.Equals(clave) Then Return True
                Next
            End If

            Return False
        End Function

        Public Function GetKeys() As List(Of TKey)
            Dim claves As New List(Of TKey)

            For i As Integer = 0 To TAMANO - 1
                If tabla(i) IsNot Nothing Then
                    For Each par In tabla(i)
                        claves.Add(par.clave)
                    Next
                End If
            Next

            Return claves
        End Function

        Public Function GetValues() As List(Of TValue)
            Dim valores As New List(Of TValue)

            For i As Integer = 0 To TAMANO - 1
                If tabla(i) IsNot Nothing Then
                    For Each par In tabla(i)
                        valores.Add(par.valor)
                    Next
                End If
            Next

            Return valores
        End Function

    End Class

End Namespace

