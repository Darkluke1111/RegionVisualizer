using Vintagestory.API.Client;
using Vintagestory.API.MathTools;
using Vintagestory.Client.NoObf;

public class LineRenderer
{

    public void RenderLine(IRenderAPI game, float posX1, float posY1, float posX2, float posY2)
    {
        MeshData mesh = new MeshData(4, 4, withNormals: false, withUv: false);
        mesh.SetMode(EnumDrawMode.LineStrip);
        int vertexIndex = 0;
        mesh.AddVertexSkipTex(posX1, posY1, 0, unchecked((int)0xFF0000FF));
        mesh.AddIndex(vertexIndex++);
        mesh.AddVertexSkipTex(posX2, posY2, 0, unchecked((int)0xFF0000FF));
        mesh.AddIndex(vertexIndex++);
        MeshRef meshref = game.UploadMesh(mesh);

        game.LineWidth = 2f;
        game.BindTexture2d(0);
        game.RenderMesh(meshref);
        meshref.Dispose();
    }

    public void RenderRectangle(IRenderAPI game, float posX1, float posY1, float posX2, float posY2)
    {
        MeshData mesh = new MeshData(4, 4, withNormals: false, withUv: false);
        mesh.SetMode(EnumDrawMode.LineStrip);
        int vertexIndex = 0;
        mesh.AddVertexSkipTex(posX1, posY1, 0, unchecked((int)0xFF0000FF));
        mesh.AddIndex(vertexIndex++);
        mesh.AddVertexSkipTex(posX2, posY1, 0, unchecked((int)0xFF0000FF));
        mesh.AddIndex(vertexIndex++);
        mesh.AddVertexSkipTex(posX2, posY2, 0, unchecked((int)0xFF0000FF));
        mesh.AddIndex(vertexIndex++);
        mesh.AddVertexSkipTex(posX1, posY2, 0, unchecked((int)0xFF0000FF));
        mesh.AddIndex(vertexIndex++);
        MeshRef meshref = game.UploadMesh(mesh);

        game.LineWidth = 2f;
        game.BindTexture2d(0);
        game.RenderMesh(meshref);
        meshref.Dispose();
    }
}