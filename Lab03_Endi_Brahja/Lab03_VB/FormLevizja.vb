Public Class FormLevizja

    Private ReadOnly rnd As New Random()

    Private Function LlogaritPozicionin(dx As Integer, dy As Integer) As Point
        Dim x As Integer = lblFTI.Left + dx
        Dim y As Integer = lblFTI.Top + dy

        If x + lblFTI.Width > ClientSize.Width Then x = 0
        If y + lblFTI.Height > ClientSize.Height Then y = 0

        Return New Point(x, y)
    End Function

    Private Sub Leviz(dx As Integer, dy As Integer)
        lblFTI.Location = LlogaritPozicionin(dx, dy)
        lblFTI.ForeColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256))
        PerditesoStatusin()
    End Sub

    Private Sub QendroLabelin()
        Dim x As Integer = (ClientSize.Width - lblFTI.Width) \ 2
        Dim y As Integer = (ClientSize.Height - lblFTI.Height) \ 2
        lblFTI.Location = New Point(x, y)
        PerditesoStatusin()
    End Sub

    Private Sub PerditesoStatusin()
        Dim c As Color = lblFTI.ForeColor
        lblStatusi.Text = $"X: {lblFTI.Left}, Y: {lblFTI.Top}, Ngjyra: #{c.R:X2}{c.G:X2}{c.B:X2}"
    End Sub

    Private Sub btnLevizX_Click(sender As Object, e As EventArgs) Handles btnLevizX.Click
        Leviz(CInt(nudHapi.Value), 0)
    End Sub

    Private Sub btnLevizY_Click(sender As Object, e As EventArgs) Handles btnLevizY.Click
        Leviz(0, CInt(nudHapi.Value))
    End Sub

    Private Sub btnRivendos_Click(sender As Object, e As EventArgs) Handles btnRivendos.Click
        QendroLabelin()
    End Sub

    Private Sub FormLevizja_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        QendroLabelin()
    End Sub

    Private Sub FormLevizja_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        QendroLabelin()
    End Sub

End Class
