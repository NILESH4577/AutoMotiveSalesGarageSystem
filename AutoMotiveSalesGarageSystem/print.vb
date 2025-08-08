Public Class Printer
    Private Shared Lines As New Queue(Of String)
    Private Shared _myfont As Font
    Private Shared prn As Printing.PrintDocument

    Shared Sub New()
        Try
            _myfont = New Font("Yu Gothic UI", 10, FontStyle.Regular, GraphicsUnit.Point)
        Catch
            _myfont = New Font("Arial", 10, FontStyle.Regular, GraphicsUnit.Point) ' Fallback font
        End Try
        prn = New Printing.PrintDocument
        AddHandler prn.PrintPage, AddressOf PrintPageHandler
    End Sub

    Public Shared Sub Print(ByVal text As String)
        Lines.Clear() ' Clear the queue to avoid leftover lines
        Dim linesarray() = text.Split(New String() {Environment.NewLine}, StringSplitOptions.None)

        For Each line As String In linesarray
            Lines.Enqueue(line)
        Next

        Dim printDialog As New PrintDialog()
        printDialog.Document = prn

        If printDialog.ShowDialog() = DialogResult.OK Then
            prn.Print()
        End If
    End Sub

    Private Shared Sub PrintPageHandler(ByVal sender As Object, ByVal e As Printing.PrintPageEventArgs)
        Try
            Dim sf As New StringFormat()
            Dim vpos As Single = e.PageSettings.HardMarginY

            While Lines.Count > 0
                Dim line As String = Lines.Dequeue
                Dim sz As SizeF = e.Graphics.MeasureString(line, _myfont, New SizeF(e.PageSettings.PrintableArea.Width, e.PageSettings.PrintableArea.Height), sf)

                Dim rct As New RectangleF(
                    e.PageSettings.HardMarginX, vpos,
                    e.PageSettings.PrintableArea.Width,
                    e.PageSettings.PrintableArea.Height)

                e.Graphics.DrawString(line, _myfont, Brushes.Black, rct)
                vpos += sz.Height

                If vpos + sz.Height > e.PageSettings.PrintableArea.Height Then
                    e.HasMorePages = True
                    Exit Sub
                End If
            End While

            e.HasMorePages = False
        Catch ex As Exception
            MessageBox.Show("Printing error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            e.HasMorePages = False
        End Try
    End Sub
End Class