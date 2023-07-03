using System.Collections;
using System.Collections.Generic;

public class Card
{
    public uint version;
    public uint leftTopNo;
    public uint rightTopNo;
    public uint leftBottomNo;
    public uint rightBottomNo;
    public uint decoFrameNo;
    public uint frameNo;
    public uint portraitNo;
    public uint effectNo;
    public uint backgroundNo;
    public uint backboardNo;

    public string message;
    public string createdAt;
    public string editionNumber;

    public Card()
    {
        this.version = 1;
        this.leftTopNo = 0;
        this.rightTopNo = 0;
        this.leftBottomNo = 0;
        this.rightBottomNo = 0;
        this.decoFrameNo = 0;
        this.frameNo = 0;
        this.portraitNo = 0;
        this.effectNo = 0;
        this.backgroundNo = 0;
        this.backboardNo = 0;

        this.message = "";
        this.createdAt = "";
        this.editionNumber = "";
    }
}
